using AutoMapper;
using AutoMapper.Configuration.Annotations;
using lng_api.Commons.Enums;
using lng_api.Entities;
using lng_api.Exceptions;
using lng_api.Models;
using lng_api.Repositories.Interfaces;
using lng_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Org.BouncyCastle.Crypto;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace lng_api.Services
{
    public class ArticleService : CrudBaseService<Article>, IArticleService
    {
        private readonly IArticleRepository _articleRepository;
        private readonly IArticleCategoryService _articleCategoryService;
        private readonly IUserService _userService;
        private readonly IReactionService _reactionService;
        private readonly INotificationService _notificationService;
        private readonly IEmailService _emailService;

        public ArticleService(IArticleRepository articleRepository, IArticleCategoryService articleCategoryService, IUserService userService, IReactionService reactionService, IMapper mapper, ILogger<ArticleService> logger, IEmailService emailService, INotificationService notificationService)
            : base(articleRepository, mapper, logger)
        {
            _articleRepository = articleRepository;
            _articleCategoryService = articleCategoryService;
            _userService = userService;
            _reactionService = reactionService;
            _emailService = emailService;
            _notificationService = notificationService;
        }

        protected override List<string> ModifiableProperties => new()
        {
            nameof(Article.IsHidden)
        };

        public async Task<List<TModel>> GetList<TModel>(string include = null, string filter = null, List<string> sort = null, System.Linq.Expressions.Expression<Func<Article, bool>> predicate = null)
        {
            var enabledCategories = (await _articleCategoryService.GetList<ArticleCategoryModel>(predicate: x => x.IsHidden == false))
                .Select(x => x.Category)
                .ToList();

            Expression<Func<Article, bool>> basePredicate = x => x.CreatedDateTime.Date == DateTime.UtcNow.Date && x.IsHidden == false && enabledCategories.Contains(x.Category);

            return await base.GetList<TModel>(include, filter, sort, basePredicate);
        }

        public async Task<List<TModel>> ODataGetList<TModel>(ODataQueryOptions<Article> queryOptions, string include = null, System.Linq.Expressions.Expression<Func<Article, bool>> predicate = null)
        {
            var enabledCategories = (await _articleCategoryService.GetList<ArticleCategoryModel>(predicate: x => x.IsHidden == false))
                .Select(x => x.Category)
                .ToList();

            Expression<Func<Article, bool>> basePredicate = x => x.IsHidden == false && enabledCategories.Contains(x.Category);

            return await base.ODataGetList<TModel>(queryOptions, include, basePredicate);
        }

        public async Task<List<Article>> GetPersonalizedNewsArticles(int userId, string include = null, string filter = null, [FromQuery] List<string> sort = null, Expression<Func<Article, bool>> predicate = null)
        {
            var enabledCategories = (await _articleCategoryService.GetList<ArticleCategoryModel>(predicate: x => x.IsHidden == false))
                .Select(x => x.Category)
                .ToList();

            var user = await _userService.GetById<User>(userId, include: $"{nameof(User.NotificationSettings)}, {nameof(User.SavedArticles)}, {nameof(User.ReactedArticles)}");

            var preferredCategories = user.NotificationSettings?
                .Where(n => n.ReceiveEmails)
                .Select(n => n.Category)
                .ToList() ?? new List<Category>();

            var savedArticleIds = user.SavedArticles?
                .Where(sa => sa.IsActive == true)
                .Select(sa => sa.ArticleId)
                .ToList() ?? new List<int>();

            var likedArticleIds = (await _reactionService.GetList<Reaction>(
                predicate: r => r.UserId == userId && r.IsActive == true && r.ReactionType == ReactionType.Like))
                .Select(r => r.ArticleId)
                .ToList();

            Expression<Func<Article, bool>> basePredicate = x => !x.IsHidden &&
                enabledCategories.Contains(x.Category) &&
                (
                    preferredCategories.Contains(x.Category) ||
                    savedArticleIds.Contains(x.ArticleId) ||
                    likedArticleIds.Contains(x.ArticleId)
                );

            return await base.GetList<Article>(include, filter, sort, basePredicate);
        }

        public async Task AddNewArticle(ArticleRequestModel model)
        { 
            var article = _mapper.Map<Article>(model);
            article.IsDeleted = false;

            if (model.ArticleFile != null && model.ArticleFile.Length > 0)
            {
                if (model.ArticleFile.Length > 10 * 1024 * 1024)
                    throw new ApiException(ErrorResponse.ErrorEnum.BadRequest, $"File size cannot exceed 10MB", null, _logger);

                var allowedTypes = new[] { "application/pdf", "application/msword", "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "text/plain", "text/html" };

                if (!allowedTypes.Contains(model.ArticleFile.ContentType))
                    throw new ApiException(ErrorResponse.ErrorEnum.ContentTypeError, $"File Type not supported", null, _logger);
            }

            using (var memoryStream = new MemoryStream())
            {
                await model.ArticleFile.CopyToAsync(memoryStream);
                article.FileData = memoryStream.ToArray();
                article.FileName = model.ArticleFile.FileName;
                article.ContentType = model.ArticleFile.ContentType;
                article.FileSize = model.ArticleFile.Length;
            }

            await base.Add<Article>(article);
            await NotifyUsers(article);
        }

        public async Task UpdateArticle(int id, ArticleRequestModel model)
        {
            var existingArticle = await _articleRepository.GetById(id);

            if (existingArticle.IsDeleted == true)
                throw new ApiException(ErrorResponse.ErrorEnum.NotFound, $"The File you are searching is deleted", null, _logger);

            if (existingArticle == null)
                throw new ApiException(ErrorResponse.ErrorEnum.BadRequest, $"There is no file with the ID: {id}", null, _logger);

            existingArticle.ArticleTitle = model.ArticleTitle;
            existingArticle.Category = model.Category;
            existingArticle.UserId = model.UserId;

            if (model.ArticleFile != null && model.ArticleFile.Length > 0)
            {
                if (model.ArticleFile.Length > 10 * 1024 * 1024)
                    throw new ApiException(ErrorResponse.ErrorEnum.BadRequest, $"File size cannot exceed 10MB", null, _logger);

                var allowedTypes = new[] { "application/pdf", "application/msword", "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "text/plain", "text/html" };

                if (!allowedTypes.Contains(model.ArticleFile.ContentType))
                    throw new ApiException(ErrorResponse.ErrorEnum.ContentTypeError, $"File Type not supported", null, _logger);
            }

            using (var memoryStream = new MemoryStream())
            {
                await model.ArticleFile.CopyToAsync(memoryStream);
                existingArticle.FileData = memoryStream.ToArray();
                existingArticle.FileName = model.ArticleFile.FileName;
                existingArticle.ContentType = model.ArticleFile.ContentType;
                existingArticle.FileSize = model.ArticleFile.Length;
            }

            var article = _mapper.Map<Article>(existingArticle);
            await base.Update<Article>(id,article);
            await NotifyUsers(article);
        }

        public async Task<ArticleDownloadModel> ExportArticle(int articleId)
        {
            var article = await _articleRepository.GetById(articleId);

            if (article == null)
                throw new ApiException(ErrorResponse.ErrorEnum.NotFound, $"Article with Id {articleId} not found", null, _logger);

            if (article.FileData == null || article.FileData.Length == 0)
                return null;

            return new ArticleDownloadModel
            {
                FileData = article.FileData,
                FileName = article.FileName,
                ContentType = article.ContentType,  
                FileSize = article.FileSize,
            };
        }

        private async Task NotifyUsers(Article article)
        {
            if (article?.Category == null)
                throw new ApiException(ErrorResponse.ErrorEnum.BadRequest, $"Article category cannot be null", null, _logger);

            var enabledCategories = (await _articleCategoryService.GetList<ArticleCategoryModel>(predicate: x => x.IsHidden == false))
                .Select(x => x.Category)
                .ToHashSet();

            if (!enabledCategories.Contains(article.Category))
                return;

            string include = $"{nameof(User.NotificationSettings)}";
            var users = await _userService.GetList<User>(include: include, predicate: user => user.IsActive == true && user.NotificationSettings.Any(emails => emails.ReceiveEmails));

            if (!users.Any()) return;

            var notificationsToInsert = new List<Notification>();

            foreach (var user in users)
            {
                var hasMatchingSettings = user.NotificationSettings
                .Any(n => n.ReceiveEmails && n.Category == article.Category);

                if (!hasMatchingSettings) continue;

                notificationsToInsert.Add(new Notification
                {
                    UserId = user.UserId,
                    ArticleId = article.ArticleId,
                    IsViewed = false
                });

                var emailBody = new StringBuilder();
                emailBody.AppendLine($"<h3>Hello {user.FirstName},</h3>");
                emailBody.AppendLine("<p>Here are the latest articles in your selected categories:</p><ul>");
                emailBody.AppendLine($"<p>Article Title: {article.ArticleTitle} with category {article.Category} having the file name {article.FileName}</p>");
                emailBody.AppendLine("</ul><p>Thank you for subscribing!</p>");
                await _emailService.SendEmailAsync(user.UserName, "Your News Update", emailBody.ToString());
            }

            if (notificationsToInsert.Any())
            {
                await _notificationService.AddRange(notificationsToInsert);
            }
        }

        public async Task DeleteArticle(int articleId)
        {
            var existingArticle = await _articleRepository.GetById(articleId);

            if (existingArticle == null)
                throw new ApiException(ErrorResponse.ErrorEnum.BadRequest, $"There is no file with the ID: {articleId}", null, _logger);

            if (existingArticle.IsDeleted == true)
                throw new ApiException(ErrorResponse.ErrorEnum.NotFound, $"The File you are searching is alredy deleted", null, _logger);

            existingArticle.IsDeleted = true;
            await base.Update<Article>(articleId, existingArticle);
        }
    }
}
