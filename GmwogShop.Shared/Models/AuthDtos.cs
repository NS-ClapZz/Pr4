namespace GmwogShop.Shared.Models
{
    public class LoginRequest
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }

    public class RegisterRequest
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public class AuthResponse
    {
        public string Token { get; set; }
        public int AccountId { get; set; }
        public string Login { get; set; }
        public string Role { get; set; }
    }
}
