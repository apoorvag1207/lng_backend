using System.Security.Cryptography;
using System.Text;

namespace lng_api.Commons.Utils
{
    public class CryptoUtils
    {
        public static string GenerateHash(string input)
        {
            using (SHA512 sha512Hash = SHA512.Create())
            {
                byte[] data = sha512Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

                var sBuilder = new StringBuilder();

                // convert to hex
                for (int i = 0; i < data.Length; i++)
                {
                    sBuilder.Append(data[i].ToString("x2"));
                }

                return sBuilder.ToString();
            }
        }


        public static string HashPassword(string hashPassword)
        {
            return GenerateHash($"{hashPassword.ToLower()}");
        }


        public static bool VerifyPassword(string rawPassword, string hashPassword)
        {
            var hashRawPassword = GenerateHash($"{rawPassword.ToLower()}");
            return hashRawPassword == hashPassword;
        }
    }
}
