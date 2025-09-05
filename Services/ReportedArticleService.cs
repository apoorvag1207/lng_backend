using AutoMapper;
using lng_api.Commons.Constants;
using lng_api.Entities;
using lng_api.Exceptions;
using lng_api.Models;
using lng_api.Repositories.Interfaces;
using lng_api.Services.Interfaces;
using System.Linq.Expressions;

namespace lng_api.Services
{
    public class ReportedArticleService : CrudBaseService<ReportedArticle>, IReportedArticleService
    {
        private readonly IReportedArticleRepository _reportedArticleRepository;
        private readonly IArticleService _articleService;
        private readonly IArticleCategoryService _articleCategoryService;

        public ReportedArticleService(IReportedArticleRepository reportedArticleRepository, IArticleService articleService, IArticleCategoryService articleCategoryService, IMapper mapper, ILogger<ReportedArticleService> logger)
            : base(reportedArticleRepository, mapper, logger)
        {
            _reportedArticleRepository = reportedArticleRepository;
            _articleService = articleService;
            _articleCategoryService = articleCategoryService;
        }

        protected override List<string> ModifiableProperties => new()
        {
            nameof(ReportedArticle.Reason)
        };

        public async Task ReportArticle(ReportedArticleModel model)
        {
            var alreadyReportedArticle = (await _reportedArticleRepository.GetList(predicate: x => x.ArticleId == model.ArticleId && x.UserId == model.UserId)).FirstOrDefault();

            if (alreadyReportedArticle != null)
                throw new ApiException(ErrorResponse.ErrorEnum.Duplicate, "You have already reported this Article", null, _logger, true);

            await base.Add<ReportedArticleModel>(model);

            int reportedCount = await GetCount(predicate: x => x.ArticleId == model.ArticleId);

            if (reportedCount > GlobalConstants.ArticleReportThreshold)
            {
                var newsArticle = await _articleService.GetById<ArticleModel>(model.ArticleId);

                if (newsArticle.IsHidden == false)
                {
                    newsArticle.IsHidden = true;
                    await _articleService.Update<ArticleModel>(newsArticle.ArticleId, newsArticle);
                }
            }
        }


        public async Task<List<TModel>> GetList<TModel>(string include = null, string filter = null, List<string> sort = null, System.Linq.Expressions.Expression<Func<ReportedArticle, bool>> predicate = null)
        {
            var enabledCategories = (await _articleCategoryService.GetList<ArticleCategoryModel>(predicate: x => x.IsHidden == false))
                .Select(x => x.Category)
                .ToList();

            Expression<Func<ReportedArticle, bool>> basePredicate = x => enabledCategories.Contains(x.Article.Category);

            var reportedArticles = await base.GetList<TModel>(include, filter, sort, basePredicate);
            var groupedArticles = reportedArticles
                .GroupBy(x => GetNewsArticleId(x))
                .Select(g => g.First())
                .ToList();

            return groupedArticles;

            //return await base.GetList<TModel>(include, filter, sort, basePredicate);

            // removed "x.NewsArticle.IsHidden == false && "
        }

        private int GetNewsArticleId<TModel>(TModel model)
        {
            var prop = typeof(TModel).GetProperty("NewsArticleId");

            if (prop == null)
                throw new ApiException(ErrorResponse.ErrorEnum.Validation, $"TModel must have NewsArticleId property");

            return (int)prop.GetValue(model);
        }
    }
}
