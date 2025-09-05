using lng_api.Commons.Enums;

namespace lng_api.Models
{
    public class NotificationSettingModel
    {
        public int NotificationSettingId { get; set; }
        public int UserId { get; set; }
        public UserModel? User { get; set; }
        public bool ReceiveEmails { get; set; }
        public Category Category { get; set; }
    }
}
