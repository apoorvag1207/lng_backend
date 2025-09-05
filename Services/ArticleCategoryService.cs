using AutoMapper;
using lng_api.Entities;
using lng_api.Repositories.Interfaces;
using lng_api.Services.Interfaces;

namespace lng_api.Services
{
    public class ArticleCategoryService : CrudBaseService<ArticleCategory>, IArticleCategoryService
    {
        private readonly IArticleCategoryRepository _articleCategoryRepository;

        public ArticleCategoryService(IArticleCategoryRepository articleCategoryRepository, IMapper mapper, ILogger<ArticleCategoryService> logger)
            : base(articleCategoryRepository, mapper, logger)
        {
            _articleCategoryRepository = articleCategoryRepository;
        }

        protected override List<string> ModifiableProperties => new()
        {
            nameof(ArticleCategory.IsHidden),
        };
    }
}
