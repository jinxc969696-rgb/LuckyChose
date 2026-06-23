using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LuckyChose.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/predictions")]
[Authorize]
public class PredictionManageController : ControllerBase
{
    private readonly IPredictionRepository _repo;
    private readonly IOperationLogService _logService;

    public PredictionManageController(IPredictionRepository repo, IOperationLogService logService)
    {
        _repo = repo;
        _logService = logService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<Prediction>>>> GetAll(
        [FromQuery] int page = 1, [FromQuery] int size = 20)
    {
        var items = await _repo.GetAllAsync(page, size);
        var total = await _repo.GetTotalCountAsync();
        return Ok(ApiResponse<PagedResponse<Prediction>>.Success(new PagedResponse<Prediction>
        {
            Items = items, Total = total, Page = page, Size = size
        }));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(long id)
    {
        await _repo.DeleteAsync(id);
        await _logService.LogAsync(GetAdminId(), "delete", "prediction", id.ToString(), "删除预测记录", HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(ApiResponse<bool>.Success(true, "删除成功"));
    }

    private long GetAdminId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        return long.TryParse(claim, out var id) ? id : 0;
    }
}
