using System.Text.Json;
using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Models.Enums;
using LuckyChose.Api.Models.Requests;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;

namespace LuckyChose.Api.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepo;
    private readonly Helpers.JwtHelper _jwtHelper;

    public UserService(IUserRepository userRepo, Helpers.JwtHelper jwtHelper)
    {
        _userRepo = userRepo;
        _jwtHelper = jwtHelper;
    }

    public async Task<UserInfo> GetProfileAsync(long userId)
    {
        var user = await _userRepo.GetByIdAsync(userId)
            ?? throw new ArgumentException("用户不存在");

        return new UserInfo
        {
            Id = user.Id,
            Username = user.Username,
            Phone = user.Phone,
            Avatar = user.Avatar,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<UserInfo> UpdateProfileAsync(long userId, UpdateProfileRequest request)
    {
        var user = await _userRepo.GetByIdAsync(userId)
            ?? throw new ArgumentException("用户不存在");

        if (request.Phone != null) user.Phone = request.Phone;
        if (request.Avatar != null) user.Avatar = request.Avatar;

        await _userRepo.UpdateAsync(user);

        return new UserInfo
        {
            Id = user.Id,
            Username = user.Username,
            Phone = user.Phone,
            Avatar = user.Avatar,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<bool> ChangePasswordAsync(long userId, ChangePasswordRequest request)
    {
        var user = await _userRepo.GetByIdAsync(userId)
            ?? throw new ArgumentException("用户不存在");

        if (!Helpers.PasswordHelper.VerifyPassword(request.OldPassword, user.PasswordHash))
            throw new ArgumentException("原密码错误");

        user.PasswordHash = Helpers.PasswordHelper.HashPassword(request.NewPassword);
        await _userRepo.UpdateAsync(user);
        return true;
    }
}
