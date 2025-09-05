using lng_api.Commons.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace lng_api.Entities
{
    public class Article : BaseEntity
    {
        [Key]
        public int ArticleId { get; set; }

        public string ArticleTitle { get; set; }

        [Column(TypeName = ("nvarchar(50)"))]
        public Category Category { get; set; }
        public bool IsHidden { get; set; }
        public bool IsDeleted { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public long FileSize { get; set; }
        public byte[]? FileData { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
        public List<SavedArticle> SavedArticles { get; set; }
        public List<Reaction> ReactedArticles { get; set; }
        public List<Notification> Notifications { get; set; }
        public List<ReportedArticle> ReportedArticles { get; set; }
    }
}
