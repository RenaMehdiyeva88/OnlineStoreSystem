using OnlineStoreSystem.BLL.DTOs.Request;
using OnlineStoreSystem.BLL.DTOs.Response;

namespace OnlineStoreSystem.BLL.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
    }
}
