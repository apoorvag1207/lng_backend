using AutoMapper;
using lng_api.Entities;

namespace lng_api.Models.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserCreationResponseModel>().ReverseMap();
            CreateMap<User, UserSignupModel>().ReverseMap();
            CreateMap<UserModel, User>().ReverseMap();
        }
    }
}
