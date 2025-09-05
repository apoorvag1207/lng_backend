using lng_api.Commons.Enums;

namespace lng_api.Models
{
    public class NotificationSettingRequestModel
    {
        public int UserId { get; set; }
        public bool ReceiveEmails { get; set; }
        public Category Category { get; set; }
    }
}
