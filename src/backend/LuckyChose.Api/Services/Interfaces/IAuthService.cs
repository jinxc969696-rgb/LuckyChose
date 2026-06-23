using LuckyChose.Api.Models.Requests;
using LuckyChose.Api.Models.Responses;

namespace LuckyChose.Api.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<bool> ForgotPasswordAsync(ForgotPasswordRequest request);
}
