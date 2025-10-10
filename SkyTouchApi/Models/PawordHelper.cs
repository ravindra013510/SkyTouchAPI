using System.Security.Cryptography;
using System.Text;

namespace SkyTouchApi.Models
{
    public static   class PasswordHelper
    {
       /* public  static byte[] HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }
       */
        public static string HashPassword(string password)
        {
            // Example using SHA256
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hashBytes = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}
