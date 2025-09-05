using lng_api.Entities;
using lng_api.Repositories.Interfaces;

namespace lng_api.Repositories
{
    public class SavedArticleRepository : CrudBaseRepository<SavedArticle>, ISavedArticleRepository
    {
        public SavedArticleRepository(AppGlobalContext context, ILogger<SavedArticleRepository> logger) : base(context, logger) { }
    }
}
