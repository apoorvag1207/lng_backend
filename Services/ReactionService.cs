using AutoMapper;
using lng_api.Entities;
using lng_api.Models;
using lng_api.Repositories.Interfaces;
using lng_api.Services.Interfaces;
using System.Linq.Expressions;

namespace lng_api.Services
{
    public class ReactionService : CrudBaseService<Reaction>, IReactionService
    {
        private readonly IReactionRepository _reactionRepository;
        private readonly IArticleCategoryService _articleCategoryService;

        public ReactionService(IReactionRepository reactionRepository, IArticleCategoryService articleCategoryService, IMapper mapper, ILogger<ReactionService> logger)
            : base(reactionRepository, mapper, logger)
        {
            _reactionRepository = reactionRepository;
            _articleCategoryService = articleCategoryService;
        }

        protected override List<string> ModifiableProperties => new()
        {
            nameof(Reaction.IsActive),
            nameof(Reaction.ReactionType)
        };

        public async Task<List<TModel>> GetList<TModel>(string include = null, string filter = null, List<string> sort = null, System.Linq.Expressions.Expression<Func<Reaction, bool>> predicate = null)
        {
            var enabledCategories = (await _articleCategoryService.GetList<ArticleCategoryModel>(predicate: x => x.IsHidden == false))
                .Select(x => x.Category)
                .ToList();

            Expression<Func<Reaction, bool>> basePredicate = x => x.Article.IsHidden == false && enabledCategories.Contains(x.Article.Category);

            return await base.GetList<TModel>(include, filter, sort, basePredicate);
        }
    }
}
