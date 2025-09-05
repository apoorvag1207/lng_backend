using AutoMapper;
using lng_api.Entities;

namespace lng_api.Models.Models.Profiles
{
    public class ReactionProfile : Profile
    {
        public ReactionProfile()
        {
            CreateMap<ReactionModel, Reaction>().ReverseMap();
        }
    }
}