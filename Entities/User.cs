using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Data;
using lng_api.Commons.Enums;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace lng_api.Entities
{
    public class User : BaseEntity
    {
        [Key]
        public int UserId { get; set; }

        public string FirstName { get; set; }
        public string? LastName { get; set; }

        public string UserName { get; set; }

        public string HashPassword { get; set; }

        public string? PhoneNumber { get; set; }

        [Column(TypeName = ("nvarchar(50)"))]
        public Gender Gender { get; set; }

        public bool? IsActive { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }
        public DateTime? LatestLogin { get; set; }

        [Column(TypeName = ("nvarchar(50)"))]
        public Role Role { get; set; }

        public List<Article> Articles { get; set; }
        public List<SavedArticle> SavedArticles { get; set; }
        public List<Reaction> ReactedArticles { get; set; }
        public List<NotificationSetting> NotificationSettings { get; set; }
        public List<Notification> Notifications { get; set; }
        public List<ReportedArticle> ReportedArticles { get; set; }
    }
}
