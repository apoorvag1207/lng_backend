using lng_api.Entities;
using lng_api.Repositories.Interfaces;

namespace lng_api.Repositories
{
    public class ArticleCategoryRepository : CrudBaseRepository<ArticleCategory>, IArticleCategoryRepository
    {
        public ArticleCategoryRepository(AppGlobalContext context, ILogger<ArticleCategoryRepository> logger) : base(context, logger) { }
    }
}
