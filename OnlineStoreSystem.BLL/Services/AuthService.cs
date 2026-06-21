using OnlineStoreSystem.DAL.Repositories.Interfaces;
using OnlineStoreSystem.BLL.Helpers;
using OnlineStoreSystem.BLL.DTOs.Request;
using OnlineStoreSystem.BLL.DTOs.Response;
using OnlineStoreSystem.DAL.Entities;
using OnlineStoreSystem.BLL.Services.Interfaces;
using OnlineStoreSystem.BLL.Services.Interfaces;

namespace OnlineStoreSystem.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly JwtHelper _jwt;

        public AuthService(IUserRepository userRepo, JwtHelper jwt)
        {
            _userRepo = userRepo;
            _jwt = jwt;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            if (await _userRepo.EmailExistsAsync(request.Email))
                throw new InvalidOperationException("Bu email artıq qeydiyyatdan keçib.");

            var user = new User
            {
                Name = request.Name,
                Email = request.Email.ToLower(),
                PasswordHash = PasswordHelper.HashPassword(request.Password)
            };

            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();

            var (token, expiresAt) = _jwt.GenerateToken(user.Id, user.Email, user.Name);
            return new AuthResponse { Token = token, Name = user.Name, Email = user.Email, ExpiresAt = expiresAt };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepo.GetByEmailAsync(request.Email)
                ?? throw new UnauthorizedAccessException("Email və ya şifrə yanlışdır.");

            if (!PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Email və ya şifrə yanlışdır.");

            var (token, expiresAt) = _jwt.GenerateToken(user.Id, user.Email, user.Name);
            return new AuthResponse { Token = token, Name = user.Name, Email = user.Email, ExpiresAt = expiresAt };
        }
    }

}
