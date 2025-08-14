using System.Security.Cryptography;

namespace LibraryAPI_WebAPI.Helpers
{
    public class RefreshTokenHelper
    {
        public static string GenerateRefreshToken()
        {
            var bytes = new byte[64]; // 512-bit
            RandomNumberGenerator.Fill(bytes);
            return Convert.ToBase64String(bytes);
        }
    }
}
