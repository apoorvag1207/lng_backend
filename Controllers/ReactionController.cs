using lng_api.Commons;
using lng_api.Entities;
using lng_api.Models;
using lng_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace lng_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AuthorizeRoles(Commons.Enums.Role.User)]
    public class ReactionController : CrudBaseController<Reaction>
    {
        private readonly IReactionService _reactionService;

        public ReactionController(IReactionService reactionService, ILogger<ReactionController> logger)
            : base(reactionService, logger)
        {
            _reactionService = reactionService;
        }

        [HttpPost]
        public async Task<ActionResult> Add(ReactionModel model)
        {
            await base.Add<ReactionModel>(model);
            return Ok();
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ReactionModel>> GetById(int id, string include = null)
        {
            return await base.GetById<ReactionModel>(id, include);
        }


        [HttpGet]
        public async Task<ActionResult<object>> GetList(string include = null, string filter = null, [FromQuery] List<string> sort = null)
        {
            return await base.GetList<ReactionModel>(include, filter, sort);
        }


        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, ReactionModel model)
        {
            await base.Update<ReactionModel>(id, model);
            return NoContent();
        }
    }
}
