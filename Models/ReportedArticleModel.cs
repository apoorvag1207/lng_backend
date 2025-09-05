namespace lng_api.Models
{
    public class ReportedArticleModel
    {
        public int ArticleReportId { get; set; }

        public int ArticleId { get; set; }

        public ArticleModel? Article { get; set; }

        public int UserId { get; set; }

        public UserModel? User { get; set; }

        public string? Reason { get; set; }
    }
}
