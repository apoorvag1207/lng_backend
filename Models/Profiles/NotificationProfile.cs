using AutoMapper;
using lng_api.Entities;

namespace lng_api.Models.Profiles
{
    public class NotificationProfile : Profile
    {
        public NotificationProfile()
        {
            CreateMap<Notification, NotificationModel>().ReverseMap();
        }
    }
}
