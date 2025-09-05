using lng_api.Commons.Constants;
using lng_api.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace lng_api.Commons.Utils
{
    public class JwtTokenGenerator
    {
        private readonly IConfiguration _configuration;
        private readonly string _jwtConfigurationKey;
        private readonly string _jwtConfigurationIssuer;
        private readonly string _jwtConfigurationAudience;
        private readonly string _jwtConfigurationDurationInMinutes;

        public JwtTokenGenerator(IConfiguration configuration)
        {
            _configuration = configuration;
            _jwtConfigurationKey = _configuration[GlobalConstants.JWTConfigKey];
            _jwtConfigurationIssuer = _configuration[GlobalConstants.JWTConfigIssuer];
            _jwtConfigurationAudience = _configuration[GlobalConstants.JWTConfigAudience];
            _jwtConfigurationDurationInMinutes = _configuration[GlobalConstants.JWTConfigDurationInMinutes];
        }

        public string GenerateToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtConfigurationKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FirstName),
                new Claim(ClaimTypes.Email, user.UserName),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
            };

            var token = new JwtSecurityToken(
                issuer: _jwtConfigurationIssuer,
                audience: _jwtConfigurationAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_jwtConfigurationDurationInMinutes)),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
