using lng_api.Commons;
using lng_api.Entities;
using lng_api.Exceptions;
using lng_api.Models;
using lng_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace lng_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[AuthorizeRoles(Commons.Enums.Role.AnyUserRole)]
    public class ArticleController : CrudBaseController<Article>
    {
        private readonly IArticleService _articleService;

        public ArticleController(IArticleService articleService, ILogger<ArticleController> logger) 
            : base (articleService, logger)
        {
            _articleService = articleService;
        }

        [HttpPost]
        public async Task<ActionResult> AddNewArticle([FromForm] ArticleRequestModel model)
        {
            try
            {
                await _articleService.AddNewArticle(model);
                return Ok();
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message, type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, nameof(AddNewArticle), ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message, type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }

        [HttpPost("export")]
        public async Task<ActionResult> ExportArticle(int articleId)
        {
            try
            {
                var articleFile = await _articleService.ExportArticle(articleId);

                if (articleFile == null)
                    return NotFound("Article File not found");

                return File(articleFile.FileData, articleFile.ContentType, articleFile.FileName);
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message, type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, nameof(ExportArticle), ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message, type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }

        [HttpGet]
        public async Task<ActionResult<object>> GetNewsArticleList(string include = null, string filter = null, [FromQuery] List<string> sort = null)
        {
            try
            {
                return await base.GetList<ArticleModel>(include, filter, sort);
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message, type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, nameof(GetNewsArticleList), ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message, type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ArticleModel>> GetNewsArticleById(int id, string include = null)
        {
            try
            {
                return await _articleService.GetById<ArticleModel>(id, include);
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message, type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, nameof(GetNewsArticleById), ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message, type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }


        [HttpGet("odata")]
        public async Task<ActionResult<List<ArticleModel>>> ODataGetList(ODataQueryOptions<Article> queryOptions, string include = null)
        {
            return await base.ODataGetList<ArticleModel>(queryOptions, include);
        }


        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromForm] ArticleRequestModel model)
        {
            await _articleService.UpdateArticle(id, model);
            return NoContent();
        }


        [HttpGet("personalized")]
        public async Task<ActionResult<object>> GetPersonalizedNewsArticles([Required] int userId, string include = null, string filter = null, [FromQuery] List<string> sort = null)
        {
            try
            {
                return await _articleService.GetPersonalizedNewsArticles(userId, include, filter, sort);
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message, type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, nameof(GetPersonalizedNewsArticles), ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message, type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteArticle(int articleId)
        {
            try
            {
                await _articleService.DeleteArticle(articleId);
                return NoContent();
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message, type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, nameof(DeleteArticle), ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message, type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }
    }
}
