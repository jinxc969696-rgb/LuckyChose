using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LuckyChose.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/logs")]
[Authorize]
public class OperationLogController : ControllerBase
{
    private readonly IOperationLogService _logService;

    public OperationLogController(IOperationLogService logService)
    {
        _logService = logService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<OperationLog>>>> GetAll(
        [FromQuery] int page = 1, [FromQuery] int size = 20, [FromQuery] string? action = null)
    {
        var items = await _logService.GetAllAsync(page, size, action);
        var total = await _logService.GetCountAsync(action);
        return Ok(ApiResponse<PagedResponse<OperationLog>>.Success(new PagedResponse<OperationLog>
        {
            Items = items, Total = total, Page = page, Size = size
        }));
    }
}
