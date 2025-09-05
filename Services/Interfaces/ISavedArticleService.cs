using lng_api.Entities;
using lng_api.Models;

namespace lng_api.Services.Interfaces
{
    public interface ISavedArticleService : ICrudBaseService<SavedArticle>
    {
        Task<int> Create<TModel>(SaveArticleRequestModel model);
        Task DeleteSavedArticle(int id);
    }
}
