namespace OnlineStoreSystem.BLL.Helpers
{
    public static class PasswordHelper
    {
        public static string HashPassword(string password) =>
            BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);

        public static bool VerifyPassword(string password, string hash) =>
            BCrypt.Net.BCrypt.Verify(password, hash);
    }

}
