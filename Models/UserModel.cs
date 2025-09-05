using lng_api.Commons.Enums;

namespace lng_api.Models
{
    public class UserModel
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string? LastName { get; set; }
        public string UserName { get; set; }
        public string? PhoneNumber { get; set; }
        public Gender Gender { get; set; }
        public bool? IsActive { get; set; }
        public Role Role { get; set; }
    }
}
