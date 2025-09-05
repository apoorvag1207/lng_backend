using lng_api.Entities;
using lng_api.Models;

namespace lng_api.Services.Interfaces
{
    public interface INotificationSettingService : ICrudBaseService<NotificationSetting>
    {
        Task CreateNotificationSetting(NotificationSettingRequestModel model);
    }
}
