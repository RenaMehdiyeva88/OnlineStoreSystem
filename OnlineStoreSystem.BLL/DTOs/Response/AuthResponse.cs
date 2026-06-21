namespace OnlineStoreSystem.BLL.DTOs.Response;

public class AuthResponse
{
    public string Token { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
}
