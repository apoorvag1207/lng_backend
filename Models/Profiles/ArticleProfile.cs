using AutoMapper;
using lng_api.Entities;

namespace lng_api.Models.Profiles
{
    public class ArticleProfile : Profile
    {
        public ArticleProfile() 
        {
            CreateMap<ArticleRequestModel, Article>().ReverseMap();
            CreateMap<Article, ArticleModel>().ReverseMap();
        }
    }
}
