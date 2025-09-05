using Microsoft.AspNetCore.OData.Query;
using System.Linq.Expressions;

namespace lng_api.Repositories.Interfaces
{
    public interface ICrudBaseRepository<T>
    {
        Task<int> Add(T entity);

        Task<List<T>> GetList(string include = null, string filter = null, List<string> sort = null, System.Linq.Expressions.Expression<Func<T, bool>> predicate = null);

        Task<List<T>> ODataGetList(ODataQueryOptions<T> queryOptions, string include = null, System.Linq.Expressions.Expression<Func<T, bool>> predicate = null);

        Task<T> GetById(int entityId, string include = null);

        Task<int> Update(T entity);

        Task<int> Delete(int entityId);

        Task<int> Delete(T entity);

        Task<int> GetCount(string filter = "", Expression<Func<T, bool>> predicate = null);

        Task<List<T>> AddRange(List<T> entities);

        Task<int> UpdateRange(List<T> entities);

        void ClearRelatedEntities(T entity);

        void ClearRelatedEntities(List<T> entities);
    }
}
