using lng_api.Entities;
using lng_api.Repositories.Interfaces;

namespace lng_api.Repositories
{
    public class ReactionRepository : CrudBaseRepository<Reaction>, IReactionRepository
    {
        public ReactionRepository(AppGlobalContext context, ILogger<ReactionRepository> logger) : base(context, logger)
        { }
    }
}
