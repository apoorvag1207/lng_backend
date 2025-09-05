using lng_api.Entities;
using lng_api.Repositories.Interfaces;

namespace lng_api.Repositories
{
    public class UserRepository : CrudBaseRepository<User>, IUserRepository
    {
        public UserRepository(AppGlobalContext context, ILogger<UserRepository> logger) : base(context, logger) { }
    }
}
