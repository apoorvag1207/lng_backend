using lng_api.Commons;
using lng_api.Entities;
using lng_api.Exceptions;
using lng_api.Models;
using lng_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace lng_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AuthorizeRoles(Commons.Enums.Role.User)]
    public class SavedArticleController : CrudBaseController<SavedArticle>
    {
        private readonly ISavedArticleService _savedArticleService;

        public SavedArticleController(ISavedArticleService savedArticleService, ILogger<SavedArticleController> logger)
            : base(savedArticleService, logger)
        {
            _savedArticleService = savedArticleService;
        }

        [HttpPost]
        public async Task<ActionResult<int>> AddSavedArticle(SaveArticleRequestModel saveArticleRequestModel)
        {
            try
            {
                return Ok(await _savedArticleService.Create<SaveArticleRequestModel>(saveArticleRequestModel));
            }
            catch (BaseException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message,
                    type: ex.ErrCode.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(AddSavedArticle)} | {ex.Message} | {System.Text.Json.JsonSerializer.Serialize(saveArticleRequestModel)}");
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message,
                    type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }


        [HttpGet]
        public async Task<ActionResult<object>> GetSavedArticleList(string include = null, string filter = null, [FromQuery] List<string> sort = null)
        {
            return await base.GetList<SavedArticleModel>(include, filter, sort);
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSavedArticle(int id)
        {
            try
            {
                await _savedArticleService.DeleteSavedArticle(id);
                return NoContent();
            }
            catch (BaseException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message,
                    type: ex.ErrCode.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(DeleteSavedArticle)} | {ex.Message} | {System.Text.Json.JsonSerializer.Serialize(id)}");
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message,
                    type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }
    }
}
