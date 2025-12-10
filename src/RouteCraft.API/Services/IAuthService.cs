using RouteCraft.Application.DTOs.Auth;

namespace RouteCraft.API.Services;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<RegisterResponse> RegisterAsync(RegisterRequest request);
    Task<VerifyEmailResponse> VerifyEmailAsync(string email, string verificationCode);
    Task<ResendVerificationCodeResponse> ResendVerificationCodeAsync(string email);
    Task<UserEmailStatusResponse> GetUserEmailStatusAsync(string userId);
}


