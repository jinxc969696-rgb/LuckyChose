using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;
using LuckyChose.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LuckyChose.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<DashboardResponse>>> GetDashboard()
    {
        var result = await _dashboardService.GetDashboardAsync();
        return Ok(ApiResponse<DashboardResponse>.Success(result));
    }
}
