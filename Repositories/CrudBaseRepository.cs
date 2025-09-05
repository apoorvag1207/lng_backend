using lng_api.Commons.Utils;
using lng_api.Commons;
using lng_api.Entities;
using lng_api.Exceptions;
using lng_api.Repositories.Interfaces;
using Microsoft.AspNetCore.OData.Query.Validator;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text.Json;

namespace lng_api.Repositories
{
    public abstract class CrudBaseRepository<T> : BaseRepository, ICrudBaseRepository<T> where T : BaseEntity
    {
        protected readonly AppGlobalContext _dbContext;
        protected readonly ILogger _logger;

        public CrudBaseRepository(AppGlobalContext appGlobalContext, ILogger logger)
        {
            _logger = logger;
            _dbContext = appGlobalContext;
        }

        public async Task<int> Add(T entity)
        {
            if (entity == null)
            {
                Dictionary<string, string> paramDict = new Dictionary<string, string>()
                {
                   { nameof(entity), "null" }
                };

                throw new ApiException(ErrorResponse.ErrorEnum.NullObject,
                  LogExtensions.GetLogMessage(nameof(Add), paramDict, nameof(entity).GetNullLog()), null, _logger);
            }

            await _dbContext.Set<T>().AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return GetPrimaryId(entity);
        }

        public async Task<int> Delete(int entityId)
        {
            if (entityId <= 0)
            {
                Dictionary<string, string> paramDict = new Dictionary<string, string>()
                {
                  { nameof(entityId), entityId.ToString() },
                };
                throw new ApiException(ErrorResponse.ErrorEnum.Validation,
                   LogExtensions.GetLogMessage(nameof(GetById), paramDict, nameof(entityId).GetInvalidIntLog()), null, _logger);
            }

            var entity = (T)Activator.CreateInstance(typeof(T));
            SetPrimaryId(entity, entityId);
            _dbContext.Set<T>().Attach(entity);
            _dbContext.Remove(entity);
            return await _dbContext.SaveChangesAsync();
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

            _dbContext.Remove(entity);
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<T> GetById(int entityId, string include = null)
        {
            if (entityId <= 0)
            {
                Dictionary<string, string> paramDict = new Dictionary<string, string>()
                {
                  { nameof(entityId), entityId.ToString() },
                };
                throw new ApiException(ErrorResponse.ErrorEnum.Validation,
                   LogExtensions.GetLogMessage(nameof(GetById), paramDict, nameof(entityId).GetInvalidIntLog()), null, _logger);
            }

            IQueryable<T> query = _dbContext.Set<T>();

            query = query.AddInclude(include);

            var entity = (T)Activator.CreateInstance(typeof(T));
            query = query.Filter<T>($"{GetPrimaryIdPropertyInfo(entity).Name} eq {entityId}");

            var result = await query.FirstOrDefaultAsync();
            return result;
        }

        public async Task<int> GetCount(string filter = "", Expression<Func<T, bool>> predicate = null)
        {
            return await (await ListQuery(filter: filter, predicate: predicate)).CountAsync();
        }

        public async Task<List<T>> GetList(string include = null, string filter = null, List<string> sort = null, Expression<Func<T, bool>> predicate = null)
        {
            var result = await (await ListQuery(include, filter, sort, predicate)).ToListAsync();
            return result;
        }

        public virtual async Task<List<T>> ODataGetList(ODataQueryOptions<T> queryOptions, string include = null, System.Linq.Expressions.Expression<Func<T, bool>> predicate = null)
        {
            IQueryable<T> queryable = _dbContext.Set<T>();

            var validationSettings = new ODataValidationSettings()
            {
                AllowedFunctions = AllowedFunctions.AllFunctions,
                AllowedQueryOptions = AllowedQueryOptions.All,
            };
            queryOptions.Validate(validationSettings);

            queryable = queryable.AddInclude<T>(include);

            if (predicate != null)
            {
                queryable = queryable.Where(predicate);
            }

            var querySettings = new ODataQuerySettings()
            {
                EnableConstantParameterization = true,
                EnableCorrelatedSubqueryBuffering = true,
                HandleReferenceNavigationPropertyExpandFilter = true,
                IgnoredQueryOptions = AllowedQueryOptions.Expand | AllowedQueryOptions.Select
            };

            queryable = (IQueryable<T>)queryOptions.ApplyTo(queryable, querySettings);

            var result = await queryable.ToListAsync();
            return result;
        }

        public async Task<int> Update(T entity)
        {
            if (entity == null)
            {
                Dictionary<string, string> paramDict = new Dictionary<string, string>()
                {
                   { nameof(entity), "null" }
                };

                throw new ApiException(ErrorResponse.ErrorEnum.NullObject,
                  LogExtensions.GetLogMessage(nameof(Add), paramDict, nameof(entity).GetNullLog()), null, _logger);
            }

            var entry = _dbContext.Entry(entity);
            if (entry.State == EntityState.Detached)
            {
                _dbContext.Attach(entity);
                entry = _dbContext.Entry(entity);
            }

            entry.State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();

            return GetPrimaryId(entity);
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

            await _dbContext.AddRangeAsync(entities);
            await _dbContext.SaveChangesAsync();
            return entities;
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

            _dbContext.UpdateRange(entities);
            return await _dbContext.SaveChangesAsync();
        }

        protected virtual async Task<IQueryable<T>> ListQuery(string include = null, string filter = "", List<string> sort = null, System.Linq.Expressions.Expression<Func<T, bool>> predicate = null)
        {
            IQueryable<T> query = _dbContext.Set<T>();

            query = query.AddInclude(include);

            query = query.Filter(filter);

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            if (sort != null)
            {
                query = query.Sort<T>(sort);
            }

            return query;
        }

        protected static PropertyInfo GetPrimaryIdPropertyInfo(T entity)
        {
            var props = entity.GetType().GetProperties();
            foreach (PropertyInfo prop in props)
            {
                object[] attrs = prop.GetCustomAttributes(true);
                foreach (object attr in attrs)
                {
                    KeyAttribute keyAttr = attr as KeyAttribute;
                    if (keyAttr != null)
                    {
                        return prop;
                    }
                }
            }

            return null;
        }

        protected static int GetPrimaryId(T entity)
        {
            var prop = GetPrimaryIdPropertyInfo(entity);
            if (prop != null)
            {
                var id = prop.GetValue(entity);
                return (int)id;
            }

            return 0;
        }

        protected static void SetPrimaryId(T entity, int id)
        {
            var prop = GetPrimaryIdPropertyInfo(entity);
            if (prop != null)
            {
                prop.SetValue(entity, id);
            }
        }

        public void ClearRelatedEntities(T entity)
        {
            // Get the type of the entity
            var entityType = entity.GetType();

            // Get the properties of the entity
            var entityProperties = entityType.GetProperties();

            // Iterate through the properties
            foreach (var property in entityProperties)
            {
                // Check if the property represents a navigation property
                if (property.PropertyType.IsClass && !property.PropertyType.Namespace.StartsWith("System"))
                {
                    // Exclude the related entity by setting it to null or detaching it
                    var relatedEntity = property.GetValue(entity);
                    if (relatedEntity != null)
                    {
                        property.SetValue(entity, null);
                    }
                }
            }
        }

        public void ClearRelatedEntities(List<T> entities)
        {
            foreach (var entity in entities)
            {
                ClearRelatedEntities(entity);
            }
        }
    }
}
