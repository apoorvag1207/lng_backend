using lng_api.Commons.Enums;

namespace lng_api.Models
{
    public class ArticleRequestModel
    {
        public string ArticleTitle { get; set; }
        public Category Category { get; set; }
        public int UserId { get; set; }
        public IFormFile ArticleFile { get; set; }
    }
}
