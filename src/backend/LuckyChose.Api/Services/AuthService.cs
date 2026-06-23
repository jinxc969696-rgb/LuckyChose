using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Helpers;
using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Models.Enums;
using LuckyChose.Api.Models.Requests;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;

namespace LuckyChose.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly JwtHelper _jwtHelper;
    private readonly ICaptchaService _captchaService;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUserRepository userRepo,
        JwtHelper jwtHelper,
        ICaptchaService captchaService,
        IConfiguration configuration)
    {
        _userRepo = userRepo;
        _jwtHelper = jwtHelper;
        _captchaService = captchaService;
        _configuration = configuration;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("用户名和密码不能为空");

        var existing = await _userRepo.GetByUsernameAsync(request.Username);
        if (existing != null)
            throw new InvalidOperationException("用户名已存在");

        var user = new User
        {
            Username = request.Username,
            PasswordHash = PasswordHelper.HashPassword(request.Password),
            Phone = request.Phone,
            Status = UserStatus.正常
        };

        user = await _userRepo.CreateAsync(user);

        var token = _jwtHelper.GenerateToken(user.Id, user.Username);

        return new AuthResponse
        {
            Token = token,
            ExpiresIn = int.Parse(_configuration["Jwt:ExpireHours"] ?? "72") * 3600,
            User = new UserInfo
            {
                Id = user.Id,
                Username = user.Username,
                Phone = user.Phone,
                Avatar = user.Avatar,
                CreatedAt = user.CreatedAt
            }
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepo.GetByUsernameAsync(request.Username);
        if (user == null)
            throw new UnauthorizedAccessException("用户名或密码错误");

        if (user.Status == UserStatus.禁用)
            throw new UnauthorizedAccessException("账户已被禁用");

        if (!PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("用户名或密码错误");

        var token = _jwtHelper.GenerateToken(user.Id, user.Username);

        return new AuthResponse
        {
            Token = token,
            ExpiresIn = int.Parse(_configuration["Jwt:ExpireHours"] ?? "72") * 3600,
            User = new UserInfo
            {
                Id = user.Id,
                Username = user.Username,
                Phone = user.Phone,
                Avatar = user.Avatar,
                CreatedAt = user.CreatedAt
            }
        };
    }

    public async Task<bool> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        var user = await _userRepo.GetByUsernameAsync(request.Username);
        if (user == null)
            throw new ArgumentException("用户不存在");

        user.PasswordHash = PasswordHelper.HashPassword(request.NewPassword);
        await _userRepo.UpdateAsync(user);
        return true;
    }
}
