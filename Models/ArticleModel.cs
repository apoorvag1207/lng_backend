using lng_api.Commons.Enums;
using lng_api.Entities;

namespace lng_api.Models
{
    public class ArticleModel
    {
        public int ArticleId { get; set; }
        public string ArticleTitle { get; set; }
        public Category Category { get; set; }
        public bool IsHidden { get; set; }
        public bool IsDeleted { get; set; }
        public bool HasFile { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime? ModifiedDatetime { get; set; }

        public User? User { get; set; }
        public List<SavedArticle>? SavedArticles { get; set; }
        public List<Reaction>? ReactedArticles { get; set; }
        public List<Notification>? Notifications { get; set; }
        public List<ReportedArticle>? ReportedArticles { get; set; }
    }
}
