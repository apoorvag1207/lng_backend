using lng_api.Entities;
using lng_api.Repositories.Interfaces;

namespace lng_api.Repositories
{
    public class ReportedArticleRepository : CrudBaseRepository<ReportedArticle>, IReportedArticleRepository
    {
        public ReportedArticleRepository(AppGlobalContext context, ILogger<ReportedArticleRepository> logger) : base(context, logger) { }
    }
}
