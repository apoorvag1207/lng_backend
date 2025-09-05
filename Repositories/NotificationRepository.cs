using lng_api.Entities;
using lng_api.Repositories.Interfaces;

namespace lng_api.Repositories
{
    public class NotificationRepository : CrudBaseRepository<Notification>, INotificationRepository
    {
        public NotificationRepository(AppGlobalContext context, ILogger<NotificationRepository> logger) : base(context, logger) { }
    }
}
