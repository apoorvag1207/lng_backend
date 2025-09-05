using lng_api.Entities;
using lng_api.Repositories.Interfaces;

namespace lng_api.Repositories
{
    public class NotificationSettingRepository : CrudBaseRepository<NotificationSetting>, INotificationSettingRepository
    {
        public NotificationSettingRepository(AppGlobalContext context, ILogger<NotificationSettingRepository> logger) : base(context, logger) { }

    }
}
