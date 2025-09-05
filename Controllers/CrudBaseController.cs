using lng_api.Commons.Utils;
using lng_api.Entities;
using lng_api.Exceptions;
using lng_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using System.Net;
using System.Text.Json;

namespace lng_api.Controllers
{
    public abstract class CrudBaseController<TEntity> : ControllerBase where TEntity : BaseEntity
    {
        protected readonly ICrudBaseService<TEntity> _crudBaseService;
        protected readonly ILogger _logger;

        public CrudBaseController(ICrudBaseService<TEntity> crudBaseService, ILogger logger)
        {
            _crudBaseService = crudBaseService;
            _logger = logger;
        }

        protected virtual async Task<ActionResult<int>> Add<TModel>(TModel model)
        {
            try
            {
                if (model == null)
                {
                    var paramDict = new Dictionary<string, string>()
                    {
                        { nameof(model), model == null?"null":JsonSerializer.Serialize(model) },
                    };
                    throw new ApiException(ErrorResponse.ErrorEnum.Validation, LogExtensions.GetLogMessage(nameof(Add), paramDict, "Invalid Feedlot Id or Model!!!"), null, _logger);
                }

                return Ok(await _crudBaseService.Add<TModel>(model));
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message,
                    type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                var paramDict = new Dictionary<string, string>()
                {
                    { nameof(model), model == null?"null":JsonSerializer.Serialize(model) },
                };

                _logger.LogErrorExt(ex, nameof(Add), paramDict, ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message,
                    type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }

        protected virtual async Task<ActionResult<int>> GetCount(string filter = null)
        {
            try
            {
                return await _crudBaseService.GetCount(filter);
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message, type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                var paramDict = new Dictionary<string, string>()
                {
                    { nameof(filter), filter },
                };

                _logger.LogErrorExt(ex, nameof(GetCount), paramDict, ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message, type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }

        protected virtual async Task<ActionResult<Object>> GetList<TModel>(string include = null, string filter = null, List<string> sort = null)
        {
            try
            {
                var result = await _crudBaseService.GetList<TModel>(include, filter, sort);
                return result;
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message, type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                var paramDict = new Dictionary<string, string>()
                {
                    { nameof(filter), filter },
                    { nameof(sort), JsonSerializer.Serialize(sort) },

                };
                _logger.LogErrorExt(ex, nameof(GetList), paramDict, ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message, type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }

        protected virtual async Task<ActionResult<List<TModel>>> ODataGetList<TModel>(ODataQueryOptions<TEntity> queryOptions, string include = null)
        {
            try
            {
                return await _crudBaseService.ODataGetList<TModel>(queryOptions, include);
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message, type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                var paramDict = new Dictionary<string, string>()
                {
                    { nameof(queryOptions), HttpContext.Request.QueryString.ToString() },
                };

                _logger.LogErrorExt(ex, System.Reflection.MethodBase.GetCurrentMethod().Name, paramDict, ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message, type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }

        protected virtual async Task<ActionResult<TModel>> GetById<TModel>(int id, string include = null)
        {
            try
            {
                var entity = await _crudBaseService.GetById<TModel>(id, include);
                if (entity == null)
                {
                    return NotFound();
                }

                return Ok(entity);
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message, type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                var paramDict = new Dictionary<string, string>()
                {
                    { nameof(id), id.ToString() },
                    { nameof(include), include }
                };

                _logger.LogErrorExt(ex, nameof(Update), paramDict, ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message, type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }

        protected virtual async Task<ActionResult> Update<TModel>(int id, TModel model)
        {
            try
            {
                return await _crudBaseService.Update<TModel>(id, model, await GetPropertyUpdates(model)) > 0 ? NoContent() : NotFound();
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message, type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                var paramDict = new Dictionary<string, string>()
                {
                    { nameof(id), id.ToString() },
                    { nameof(model), JsonSerializer.Serialize(model) }
                };

                _logger.LogErrorExt(ex, nameof(Update), paramDict, ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message, type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }

        protected virtual async Task<ActionResult> DeleteBase(int id)
        {
            try
            {
                return await _crudBaseService.Delete(id) > 0 ? NoContent() : NotFound();
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message, type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                var paramDict = new Dictionary<string, string>()
                {
                    { nameof(id), id.ToString() }
                };

                _logger.LogErrorExt(ex, nameof(DeleteBase), paramDict, ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message, type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }

        protected virtual Task<List<string>> GetPropertyUpdates<T>(T model)
        {
            var properties = new List<string>();
            var type = typeof(T);

            foreach (var property in type.GetProperties())
            {
                var value = property.GetValue(model);
                if (value != null && !(value is string s && string.IsNullOrWhiteSpace(s)))
                    properties.Add(property.Name);
            }

            return Task.FromResult(properties);
        }
    }
}
