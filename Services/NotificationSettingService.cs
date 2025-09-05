using AutoMapper;
using lng_api.Entities;
using lng_api.Exceptions;
using lng_api.Models;
using lng_api.Repositories.Interfaces;
using lng_api.Services.Interfaces;

namespace lng_api.Services
{
    public class NotificationSettingService : CrudBaseService<NotificationSetting>, INotificationSettingService
    {
        private readonly INotificationSettingRepository _notificationSettingRepository;

        public NotificationSettingService(INotificationSettingRepository notificationSettingRepository, IMapper mapper, ILogger<NotificationService> logger)
            : base(notificationSettingRepository, mapper, logger)
        {
            _notificationSettingRepository = notificationSettingRepository;
        }

        protected override List<string> ModifiableProperties => new()
        {
            nameof(NotificationSetting.ReceiveEmails),
            nameof(NotificationSetting.Category),
        };

        public async Task CreateNotificationSetting(NotificationSettingRequestModel model)
        {
            string filter = $"UserId eq {model.UserId}";
            var notificationSettings = await _notificationSettingRepository.GetList(null, filter, null);

            if (notificationSettings != null && notificationSettings.Any(ns => ns.Category == model.Category))
                throw new ApiException(ErrorResponse.ErrorEnum.Duplicate, $"An setting with category {model.Category} is already present", null, _logger);

            await base.Add<NotificationSettingRequestModel>(model);
        }
    }
}
