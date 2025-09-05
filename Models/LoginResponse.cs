namespace lng_api.Models
{
    public class LoginResponse
    {
        public string Name { get; set; }
        public string Token { get; set; }
        public string Role { get; set; }
        public int UserId { get; set; }
        public string RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }
    }
}
