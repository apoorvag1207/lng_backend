using AutoMapper;
using lng_api.Entities;

namespace lng_api.Models.Models.Profiles
{
    public class ReportedArticleProfile : Profile
    {
        public ReportedArticleProfile()
        {
            CreateMap<ReportedArticleModel, ReportedArticle>().ReverseMap();
        }
    }
}