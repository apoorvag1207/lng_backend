using lng_api.Entities;
using lng_api.Repositories.Interfaces;

namespace lng_api.Repositories
{
    public class ArticleRepository : CrudBaseRepository<Article>, IArticleRepository
    {
        public ArticleRepository(AppGlobalContext context, ILogger<ArticleRepository> logger) : base(context, logger) { }
    }
}
