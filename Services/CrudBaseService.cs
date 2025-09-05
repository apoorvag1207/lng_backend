using AutoMapper;
using lng_api.Commons.Utils;
using lng_api.Entities;
using lng_api.Exceptions;
using lng_api.Repositories.Interfaces;
using lng_api.Services.Interfaces;
using Microsoft.AspNetCore.OData.Query;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;

namespace lng_api.Services
{
    public abstract class CrudBaseService<T> : BaseService, ICrudBaseService<T> where T : BaseEntity
    {
        protected readonly IMapper _mapper;
        protected readonly ICrudBaseRepository<T> _crudBaseRepository;
        protected readonly ILogger _logger;

        protected abstract List<string> ModifiableProperties
        {
            get;
        }

        protected virtual string ModifiableInclude => null;

        public CrudBaseService(ICrudBaseRepository<T> crudBaseRepository, IMapper mapper, ILogger logger)
        {
            _crudBaseRepository = crudBaseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<int> Add<TModel>(TModel model)
        {
            if (model == null)
            {
                Dictionary<string, string> paramDict = new Dictionary<string, string>()
                {
                    { nameof(model), "null" }
                };

                throw new ApiException(ErrorResponse.ErrorEnum.NullObject,
                    LogExtensions.GetLogMessage(nameof(Add), paramDict, nameof(model).GetNullLog()), null, _logger);
            }

            return await _crudBaseRepository.Add(_mapper.Map<TModel, T>(model));
        }

        public async Task<int> Delete(int id)
        {
            if (id <= 0)
            {
                Dictionary<string, string> paramDict = new Dictionary<string, string>()
                {
                    { nameof(id), id.ToString() },
                };

                throw new ApiException(ErrorResponse.ErrorEnum.Validation,
                    LogExtensions.GetLogMessage(nameof(Update), paramDict, nameof(id).GetInvalidIntLog()), null, _logger);
            }

            return await _crudBaseRepository.Delete(id);
        }

        public async Task<int> Delete(T entity)
        {
            if (entity == null)
            {
                Dictionary<string, string> paramDict = new Dictionary<string, string>()
                {
                  { nameof(entity), JsonSerializer.Serialize(entity) },
                };
                throw new ApiException(ErrorResponse.ErrorEnum.NullObject,
                   LogExtensions.GetLogMessage(nameof(GetById), paramDict, nameof(entity).GetNullOrEmptyLog()), null, _logger);
            }

            return await _crudBaseRepository.Delete(entity);
        }

        public async Task<TModel> GetById<TModel>(int id, string include = null)
        {
            if (id <= 0)
            {
                Dictionary<string, string> paramDict = new Dictionary<string, string>()
                {
                    { nameof(id), id.ToString() },
                };

                throw new ApiException(ErrorResponse.ErrorEnum.Validation,
                    LogExtensions.GetLogMessage(nameof(Update), paramDict, nameof(id).GetInvalidIntLog()), null, _logger);
            }

            var entity = await _crudBaseRepository.GetById(id, include);
            return _mapper.Map<T, TModel>(entity);
        }

        public async Task<int> GetCount(string filter = null, Expression<Func<T, bool>> predicate = null)
        {
            return await _crudBaseRepository.GetCount(filter, predicate);
        }

        public async Task<List<TModel>> GetList<TModel>(string include = null, string filter = null, List<string> sort = null, Expression<Func<T, bool>> predicate = null)
        {
            return _mapper.Map<List<T>, List<TModel>>(await _crudBaseRepository.GetList(include, filter, sort, predicate));
        }

        public virtual async Task<List<TModel>> ODataGetList<TModel>(ODataQueryOptions<T> queryOptions, string include = null, System.Linq.Expressions.Expression<Func<T, bool>> predicate = null)
        {
            return _mapper.Map<List<T>, List<TModel>>(await _crudBaseRepository.ODataGetList(queryOptions, include, predicate));
        }

        public async Task<int> Update<TModel>(int entityId, TModel model, List<string> updatedProperties = null)
        {
            if (entityId <= 0 || model == null)
            {
                Dictionary<string, string> paramDict = new Dictionary<string, string>()
                {
                    { nameof(entityId), entityId.ToString() },
                    { nameof(model), model == null?"null":JsonSerializer.Serialize(model) },
                };

                throw new ApiException(ErrorResponse.ErrorEnum.Validation,
                    LogExtensions.GetLogMessage(nameof(Update), paramDict, "Invalid Id or Model".GetInvalidIntLog()), null, _logger);
            }

            T baseEntity = await _crudBaseRepository.GetById(entityId, ModifiableInclude);

            return await Update<TModel>(baseEntity, model, updatedProperties);
        }

        public async Task<int> Update<TModel>(T baseEntity, TModel model, List<string> updatedProperties = null)
        {
            if (baseEntity == null)
            {
                throw new ApiException(ErrorResponse.ErrorEnum.NotFound,
                    LogExtensions.GetLogMessage(nameof(Update), null, nameof(baseEntity).GetNullOrEmptyLog()), null, _logger);
            }

            ApplyProprertyUpdates<TModel>(baseEntity, model, updatedProperties);
            return await _crudBaseRepository.Update(baseEntity);
        }

        public virtual async Task<List<T>> AddRange(List<T> entities)
        {
            if (entities == null || entities.Count <= 0)
            {
                Dictionary<string, string> paramDict = new Dictionary<string, string>()
                {
                   { nameof(entities), JsonSerializer.Serialize(entities) },
                };

                throw new ApiException(ErrorResponse.ErrorEnum.NullObject,
                LogExtensions.GetLogMessage(nameof(AddRange), paramDict, nameof(entities).GetNullOrEmptyLog()), null, _logger);
            }

            return await _crudBaseRepository.AddRange(entities);
        }

        public virtual async Task<int> UpdateRange(List<T> entities)
        {
            if (entities == null || entities.Count <= 0)
            {
                Dictionary<string, string> paramDict = new Dictionary<string, string>()
                {
                   { nameof(entities), JsonSerializer.Serialize(entities) },
                };

                throw new ApiException(ErrorResponse.ErrorEnum.NullObject,
                LogExtensions.GetLogMessage(nameof(UpdateRange), paramDict, nameof(entities).GetNullOrEmptyLog()), null, _logger);
            }

            return await _crudBaseRepository.UpdateRange(entities);
        }

        protected virtual void ApplyProprertyUpdates<TModel>(T entity, TModel model, List<string> updatedProperties = null)
        {
            var newEntity = _mapper.Map<TModel, T>(model);
            var updatable = updatedProperties != null && updatedProperties.Count > 0 ? ModifiableProperties.Intersect(updatedProperties, StringComparer.OrdinalIgnoreCase) : ModifiableProperties;
            var props = newEntity.GetType().GetProperties();
            foreach (PropertyInfo prop in props)
            {
                if (updatable.Contains(prop.Name))
                {
                    var val = prop.GetValue(newEntity);
                    var entityProp = entity.GetType().GetProperty(prop.Name, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
                    if (entityProp != null)
                    {
                        entityProp.SetValue(entity, val);
                    }
                }
            }
        }
    }
}
