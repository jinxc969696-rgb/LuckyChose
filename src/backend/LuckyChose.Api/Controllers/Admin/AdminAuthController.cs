using LuckyChose.Api.Models.Requests;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LuckyChose.Api.Controllers.Admin;

[ApiController]
[Route("api/admin")]
public class AdminAuthController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly IOperationLogService _logService;

    public AdminAuthController(IAdminService adminService, IOperationLogService logService)
    {
        _adminService = adminService;
        _logService = logService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login([FromBody] AdminLoginRequest request)
    {
        var result = await _adminService.LoginAsync(request.Username, request.Password);
        await _logService.LogAsync(result.User.Id, "login", "admin", null, "管理员登录", HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(ApiResponse<AuthResponse>.Success(result, "登录成功"));
    }
}
