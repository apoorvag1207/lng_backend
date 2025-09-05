using System.ComponentModel.DataAnnotations;

namespace lng_api.Entities
{
    public class ReportedArticle : BaseEntity
    {
        [Key]
        public int ArticleReportId { get; set; }

        public int UserId { get; set; }

        public User User { get; set; }

        public Article Article { get; set; }

        public int ArticleId { get; set; }

        public string? Reason { get; set; }
    }
}
