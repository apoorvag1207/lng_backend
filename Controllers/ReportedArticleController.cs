using lng_api.Commons;
using lng_api.Entities;
using lng_api.Models;
using lng_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace lng_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportedArticleController : CrudBaseController<ReportedArticle>
    {
        private readonly IReportedArticleService _reportedArticleService;

        public ReportedArticleController(IReportedArticleService reportedArticleService, ILogger<ReportedArticleController> logger)
            : base(reportedArticleService, logger)
        {
            _reportedArticleService = reportedArticleService;
        }


        [HttpPost]
        [AuthorizeRoles(Commons.Enums.Role.User)]
        public async Task<ActionResult> Add(ReportedArticleModel model)
        {
            await _reportedArticleService.ReportArticle(model);
            return Ok();
        }


        [HttpGet]
        [AuthorizeRoles(Commons.Enums.Role.Admin)]
        public async Task<ActionResult<object>> GetList(string include = null, string filter = null, [FromQuery] List<string> sort = null)
        {
            return await base.GetList<ReportedArticleModel>(include, filter, sort);
        }


        [HttpGet("{id}")]
        [AuthorizeRoles(Commons.Enums.Role.Admin)]
        public async Task<ActionResult<ReportedArticleModel>> GetById(int id, string include = null)
        {
            return await base.GetById<ReportedArticleModel>(id, include);
        }


        [HttpPut("{id}")]
        [AuthorizeRoles(Commons.Enums.Role.Admin)]
        public async Task<ActionResult> Update(int id, ReportedArticleModel model)
        {
            await base.Update<ReportedArticleModel>(id, model);
            return NoContent();
        }
    }
}
