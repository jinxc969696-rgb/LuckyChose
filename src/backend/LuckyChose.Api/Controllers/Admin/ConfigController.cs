using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Models.Requests;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LuckyChose.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/configs")]
[Authorize]
public class ConfigController : ControllerBase
{
    private readonly IConfigService _configService;
    private readonly IOperationLogService _logService;

    public ConfigController(IConfigService configService, IOperationLogService logService)
    {
        _configService = configService;
        _logService = logService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<SystemConfig>>>> GetAll()
    {
        var result = await _configService.GetAllAsync();
        return Ok(ApiResponse<List<SystemConfig>>.Success(result));
    }

    [HttpPut]
    public async Task<ActionResult<ApiResponse<bool>>> Update([FromBody] ConfigRequest request)
    {
        await _configService.UpdateAsync(request.ConfigKey, request.ConfigValue, request.Description);
        await _logService.LogAsync(GetAdminId(), "update", "config", request.ConfigKey, $"更新配置：{request.ConfigKey}", HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(ApiResponse<bool>.Success(true, "更新成功"));
    }

    private long GetAdminId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        return long.TryParse(claim, out var id) ? id : 0;
    }
}
