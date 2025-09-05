using AutoMapper;
using lng_api.Entities;

namespace lng_api.Models.Profiles
{
    public class SavedArticleProfile : Profile
    {
        public SavedArticleProfile()
        {
            CreateMap<SaveArticleRequestModel, SavedArticle>().ReverseMap();
            CreateMap<SavedArticle, SavedArticleModel>().ReverseMap();
        }
    }
}
