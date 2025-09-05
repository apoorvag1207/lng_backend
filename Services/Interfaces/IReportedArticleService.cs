using lng_api.Entities;
using lng_api.Models;

namespace lng_api.Services.Interfaces
{
    public interface IReportedArticleService : ICrudBaseService<ReportedArticle>
    {
        Task ReportArticle(ReportedArticleModel model);
    }
}
