using lng_api.Commons.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace lng_api.Entities
{
    public class NotificationSetting : BaseEntity
    {
        [Key]
        public int NotificationSettingId { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public bool ReceiveEmails { get; set; }

        [Column(TypeName = ("nvarchar(50)"))]
        public Category Category { get; set; }
    }
}
