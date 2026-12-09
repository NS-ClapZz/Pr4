using Microsoft.AspNetCore.Identity;

namespace GmwogShop.Api.Helpers
{
    public static class PasswordHelper
    {
        private static readonly PasswordHasher<string> Hasher = new PasswordHasher<string>();

        public static string Hash(string login, string password)
        {
            return Hasher.HashPassword(login, password);
        }

        public static bool Verify(string login, string password, string hash)
        {
            var result = Hasher.VerifyHashedPassword(login, hash, password);
            return result != PasswordVerificationResult.Failed;
        }
    }
}
