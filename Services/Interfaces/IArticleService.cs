using lng_api.Entities;
using lng_api.Models;
using Microsoft.AspNetCore.Mvc;

namespace lng_api.Services.Interfaces
{
    public interface IArticleService : ICrudBaseService<Article>
    {
        Task AddNewArticle(ArticleRequestModel model);
        Task<ArticleDownloadModel> ExportArticle(int articleId);
        Task<List<Article>> GetPersonalizedNewsArticles(int userId, string include = null, string filter = null, [FromQuery] List<string> sort = null, System.Linq.Expressions.Expression<Func<Article, bool>> predicate = null);
        Task UpdateArticle(int id, ArticleRequestModel model);
        Task DeleteArticle(int articleId);
    }
}
