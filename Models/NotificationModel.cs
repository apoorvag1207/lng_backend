namespace lng_api.Models
{
    public class NotificationModel
    {
        public int NotificationId { get; set; }
        public bool IsViewed { get; set; }

        public int UserId { get; set; }
        public UserModel? User { get; set; }

        public int ArticleId { get; set; }
        public ArticleModel? Article { get; set; }
    }
}
