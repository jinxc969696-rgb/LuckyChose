using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Models.Requests;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LuckyChose.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/versions")]
[Authorize]
public class VersionController : ControllerBase
{
    private readonly IVersionService _versionService;
    private readonly IOperationLogService _logService;

    public VersionController(IVersionService versionService, IOperationLogService logService)
    {
        _versionService = versionService;
        _logService = logService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<VersionUpdate>>>> GetAll()
    {
        var result = await _versionService.GetAllAsync();
        return Ok(ApiResponse<List<VersionUpdate>>.Success(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<VersionUpdate>>> Create([FromBody] VersionRequest request)
    {
        var result = await _versionService.CreateAsync(request);
        await _logService.LogAsync(GetAdminId(), "create", "version", result.Id.ToString(), $"创建版本：{request.VersionName}", HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(ApiResponse<VersionUpdate>.Success(result, "创建成功"));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<VersionUpdate>>> Update(long id, [FromBody] VersionRequest request)
    {
        await _versionService.UpdateAsync(id, request);
        await _logService.LogAsync(GetAdminId(), "update", "version", id.ToString(), $"更新版本：{request.VersionName}", HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(ApiResponse<VersionUpdate>.Success(null!, "更新成功"));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(long id)
    {
        await _versionService.DeleteAsync(id);
        await _logService.LogAsync(GetAdminId(), "delete", "version", id.ToString(), "删除版本记录", HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(ApiResponse<bool>.Success(true, "删除成功"));
    }

    private long GetAdminId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        return long.TryParse(claim, out var id) ? id : 0;
    }
}
