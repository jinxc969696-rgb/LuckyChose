using System.Security.Claims;
using LuckyChose.Api.Models.Requests;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LuckyChose.Api.Controllers;

[ApiController]
[Route("api/user")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    private long GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? User.FindFirst("userId")?.Value;
        return long.Parse(claim ?? "0");
    }

    [HttpGet("profile")]
    public async Task<ActionResult<ApiResponse<UserInfo>>> GetProfile()
    {
        var result = await _userService.GetProfileAsync(GetUserId());
        return Ok(ApiResponse<UserInfo>.Success(result));
    }

    [HttpPut("profile")]
    public async Task<ActionResult<ApiResponse<UserInfo>>> UpdateProfile(
        [FromBody] UpdateProfileRequest request)
    {
        var result = await _userService.UpdateProfileAsync(GetUserId(), request);
        return Ok(ApiResponse<UserInfo>.Success(result, "更新成功"));
    }

    [HttpPut("password")]
    public async Task<ActionResult<ApiResponse<bool>>> ChangePassword(
        [FromBody] ChangePasswordRequest request)
    {
        await _userService.ChangePasswordAsync(GetUserId(), request);
        return Ok(ApiResponse<bool>.Success(true, "密码修改成功"));
    }
}
