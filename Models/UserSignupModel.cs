using lng_api.Commons.Enums;

namespace lng_api.Models
{
    public class UserSignupModel
    {
        public string FirstName { get; set; }

        public string? LastName { get; set; }

        public string UserName { get; set; }

        public string HashPassword { get; set; }

        public string? PhoneNumber { get; set; }

        public Gender Gender { get; set; }
    }
}
