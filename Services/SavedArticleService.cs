using AutoMapper;
using lng_api.Entities;
using lng_api.Exceptions;
using lng_api.Models;
using lng_api.Repositories.Interfaces;
using lng_api.Services.Interfaces;
using System.Linq.Expressions;

namespace lng_api.Services
{
    public class SavedArticleService : CrudBaseService<SavedArticle>, ISavedArticleService
    {
        private readonly ISavedArticleRepository _savedArticleRepository;
        private readonly IArticleCategoryService _articleCategoryService;

        public SavedArticleService(ISavedArticleRepository savedArticleRepository, IArticleCategoryService articleCategoryService, IMapper mapper, ILogger<SavedArticleService> logger)
            : base(savedArticleRepository, mapper, logger)
        {
            _savedArticleRepository = savedArticleRepository;
            _articleCategoryService = articleCategoryService;
        }

        protected override List<string> ModifiableProperties => new()
        {
            nameof(SavedArticle.IsActive)
        };

        public async Task<int> Create<TModel>(SaveArticleRequestModel saveArticleRequestModel)
        {
            var newSavedArticle = _mapper.Map<SavedArticle>(saveArticleRequestModel);

            string filter = $"UserId eq {saveArticleRequestModel.UserId}";
            Expression<Func<SavedArticle, bool>> predicate = x => x.ArticleId == saveArticleRequestModel.ArticleId;
            var oldSavedArticle = (await base.GetList<SavedArticle>(null, filter, null, predicate)).FirstOrDefault();

            if (oldSavedArticle != null && oldSavedArticle.IsActive == true)
                throw new ApiException(ErrorResponse.ErrorEnum.Duplicate, $"This article is already saved", null, _logger, true);

            if (oldSavedArticle != null && oldSavedArticle.IsActive == false)
            {
                oldSavedArticle.IsActive = true;
                return await base.Update<SavedArticle>(oldSavedArticle, oldSavedArticle);
            }

            newSavedArticle.IsActive = true;
            return await base.Add<SavedArticle>(newSavedArticle);
        }

        public async Task DeleteSavedArticle(int id)
        {
            var articleSaved = await base.GetById<SavedArticle>(id);
            articleSaved.IsActive = false;
            await base.Update<SavedArticle>(articleSaved, articleSaved);
        }

        public async Task<List<TModel>> GetList<TModel>(string include = null, string filter = null, List<string> sort = null, System.Linq.Expressions.Expression<Func<SavedArticle, bool>> predicate = null)
        {
            var enabledCategories = (await _articleCategoryService.GetList<ArticleCategoryModel>(predicate: x => x.IsHidden == false))
                .Select(x => x.Category)
                .ToList();

            Expression<Func<SavedArticle, bool>> basePredicate = x => x.IsActive == true && x.Article.IsHidden == false && enabledCategories.Contains(x.Article.Category);

            return await base.GetList<TModel>(include, filter, sort, basePredicate);
        }
    }
}
