using AutoMapper;
using lng_api.Entities;

namespace lng_api.Models.Profiles
{
    public class ArticleCategoryProfile : Profile
    {
        public ArticleCategoryProfile() 
        {
            CreateMap<ArticleCategoryModel, ArticleCategory>().ReverseMap();
        }
    }
}
