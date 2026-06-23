using Microsoft.EntityFrameworkCore;
using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Helpers;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;

namespace LuckyChose.Api.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepo;
    private readonly JwtHelper _jwtHelper;
    private readonly IConfiguration _configuration;

    public AdminService(
        IAdminRepository adminRepo,
        JwtHelper jwtHelper,
        IConfiguration configuration)
    {
        _adminRepo = adminRepo;
        _jwtHelper = jwtHelper;
        _configuration = configuration;
    }

    public async Task<AuthResponse> LoginAsync(string username, string password)
    {
        var admin = await _adminRepo.GetByUsernameAsync(username)
            ?? throw new UnauthorizedAccessException("用户名或密码错误");

        if (!admin.Status)
            throw new UnauthorizedAccessException("账户已被禁用");

        if (!PasswordHelper.VerifyPassword(password, admin.PasswordHash))
            throw new UnauthorizedAccessException("用户名或密码错误");

        var token = _jwtHelper.GenerateToken(admin.Id, admin.Username, admin.Role);

        return new AuthResponse
        {
            Token = token,
            ExpiresIn = int.Parse(_configuration["Jwt:ExpireHours"] ?? "72") * 3600,
            User = new UserInfo
            {
                Id = admin.Id,
                Username = admin.Username,
                CreatedAt = admin.CreatedAt
            }
        };
    }
}

// Additional admin repository
public interface IAdminRepository
{
    Task<Models.Entities.Admin?> GetByUsernameAsync(string username);
}

public class AdminRepository : IAdminRepository
{
    private readonly Data.AppDbContext _context;

    public AdminRepository(Data.AppDbContext context)
    {
        _context = context;
    }

    public async Task<Models.Entities.Admin?> GetByUsernameAsync(string username)
    {
        return await _context.Admins
            .FirstOrDefaultAsync(a => a.Username == username);
    }
}
