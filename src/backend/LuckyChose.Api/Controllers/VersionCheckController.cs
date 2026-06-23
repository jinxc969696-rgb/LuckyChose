using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LuckyChose.Api.Controllers;

[ApiController]
[Route("api/version")]
public class VersionCheckController : ControllerBase
{
    private readonly IVersionService _versionService;

    public VersionCheckController(IVersionService versionService)
    {
        _versionService = versionService;
    }

    [HttpGet("check")]
    public async Task<ActionResult<ApiResponse<VersionCheckResponse>>> Check(
        [FromQuery] int platform = 2, [FromQuery] int currentVersionCode = 1)
    {
        var result = await _versionService.CheckVersionAsync(platform, currentVersionCode);
        return Ok(ApiResponse<VersionCheckResponse>.Success(result));
    }
}
