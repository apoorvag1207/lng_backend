using lng_api.Commons;
using lng_api.Entities;
using lng_api.Models;
using lng_api.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace lng_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AuthorizeRoles(Commons.Enums.Role.Admin)]
    public class ArticleCategoryController : CrudBaseController<ArticleCategory>
    {
        private readonly IArticleCategoryService _articleCategoryService;

        public ArticleCategoryController(IArticleCategoryService articleCategoryService, ILogger<ArticleCategoryController> logger)
            : base (articleCategoryService, logger)
        {
            _articleCategoryService = articleCategoryService;
        }

        [HttpPost]
        public async Task<ActionResult> Add(ArticleCategoryModel newsCategory)
        {
            await base.Add<ArticleCategoryModel>(newsCategory);
            return Ok();
        }


        [HttpGet]
        public async Task<ActionResult<object>> GetList(string include = null, string filter = null, [FromQuery] List<string> sort = null)
        {
            return await base.GetList<ArticleCategoryModel>(include, filter, sort);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ArticleCategoryModel>> GetById(int id, string include = null)
        {
            return await base.GetById<ArticleCategoryModel>(id, include);
        }


        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, ArticleCategoryModel model)
        {
            await base.Update<ArticleCategoryModel>(id, model);
            return NoContent();
        }
    }
}
