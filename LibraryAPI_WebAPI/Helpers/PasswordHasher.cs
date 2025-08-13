using System.Security.Cryptography;
using System.Text;

namespace LibraryAPI_WebAPI.Helpers
{
    public static class PasswordHasher
    {
        public static string Hash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes); // .NET 5+
        }
        public static bool Verify(string input, string hashed) => Hash(input) == hashed;
    }
}

