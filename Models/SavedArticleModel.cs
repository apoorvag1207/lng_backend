namespace lng_api.Models
{
    public class SavedArticleModel
    {
        public int SavedArticleId { get; set; }
        public bool? IsActive { get; set; }

        public int UserId { get; set; }
        public UserModel? User { get; set; }

        public int ArticleId { get; set; }
        public ArticleModel? Article { get; set; }
    }
}
