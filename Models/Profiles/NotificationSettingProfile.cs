using AutoMapper;
using lng_api.Entities;

namespace lng_api.Models.Models.Profiles
{
    public class NotificationSettingProfile : Profile
    {
        public NotificationSettingProfile()
        {
            CreateMap<NotificationSettingRequestModel, NotificationSetting>().ReverseMap();
            CreateMap<NotificationSetting, NotificationSettingModel>().ReverseMap();
        }
    }
}