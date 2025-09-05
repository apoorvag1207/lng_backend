using System.ComponentModel.DataAnnotations;

namespace lng_api.Entities
{
    public class Notification : BaseEntity
    {
        [Key]
        public int NotificationId { get; set; }
        public bool IsViewed { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int ArticleId { get; set; }
        public Article Article { get; set; }
    }
}
