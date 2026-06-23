using LuckyChose.Api.Models.Requests;
using LuckyChose.Api.Models.Responses;

namespace LuckyChose.Api.Services.Interfaces;

public interface IUserService
{
    Task<UserInfo> GetProfileAsync(long userId);
    Task<UserInfo> UpdateProfileAsync(long userId, UpdateProfileRequest request);
    Task<bool> ChangePasswordAsync(long userId, ChangePasswordRequest request);
}
