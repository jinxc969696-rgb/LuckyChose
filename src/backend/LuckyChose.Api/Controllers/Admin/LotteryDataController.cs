using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Models.Requests;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LuckyChose.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/lottery/data")]
[Authorize]
public class LotteryDataController : ControllerBase
{
    private readonly ILotteryDataRepository _repo;
    private readonly IOperationLogService _logService;
    private readonly ILotteryFetchService _fetchService;

    public LotteryDataController(
        ILotteryDataRepository repo,
        IOperationLogService logService,
        ILotteryFetchService fetchService)
    {
        _repo = repo;
        _logService = logService;
        _fetchService = fetchService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<LotteryDatum>>>> GetAll(
        [FromQuery] int type = 1, [FromQuery] int page = 1, [FromQuery] int size = 20)
    {
        var items = await _repo.GetHistoryAsync(type, page, size);
        var total = await _repo.GetHistoryCountAsync(type);
        return Ok(ApiResponse<PagedResponse<LotteryDatum>>.Success(new PagedResponse<LotteryDatum>
        {
            Items = items, Total = total, Page = page, Size = size
        }));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<LotteryDatum>>> Create([FromBody] LotteryDataRequest request)
    {
        if (await _repo.ExistsAsync(request.LotteryType, request.Period))
            throw new InvalidOperationException("该期号已存在");

        var data = new LotteryDatum
        {
            LotteryType = (Models.Enums.LotteryType)request.LotteryType,
            Period = request.Period,
            DrawDate = request.DrawDate,
            Red1 = request.Red1, Red2 = request.Red2, Red3 = request.Red3,
            Red4 = request.Red4, Red5 = request.Red5, Red6 = request.Red6,
            Blue1 = request.Blue1, Blue2 = request.Blue2,
            SalesAmount = request.SalesAmount, PoolAmount = request.PoolAmount
        };

        var result = await _repo.AddAsync(data);
        await _logService.LogAsync(GetAdminId(), "create", "lottery_data", result.Id.ToString(), $"添加开奖数据：{request.Period}", HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(ApiResponse<LotteryDatum>.Success(result, "添加成功"));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<LotteryDatum>>> Update(long id, [FromBody] LotteryDataRequest request)
    {
        var existing = await _repo.GetByPeriodAsync(request.LotteryType, request.Period);
        if (existing != null && existing.Id != id)
            throw new InvalidOperationException("该期号已存在");

        var data = new LotteryDatum
        {
            Id = id,
            LotteryType = (Models.Enums.LotteryType)request.LotteryType,
            Period = request.Period,
            DrawDate = request.DrawDate,
            Red1 = request.Red1, Red2 = request.Red2, Red3 = request.Red3,
            Red4 = request.Red4, Red5 = request.Red5, Red6 = request.Red6,
            Blue1 = request.Blue1, Blue2 = request.Blue2,
            SalesAmount = request.SalesAmount, PoolAmount = request.PoolAmount
        };

        await _repo.UpdateAsync(data);
        await _logService.LogAsync(GetAdminId(), "update", "lottery_data", id.ToString(), $"更新开奖数据：{request.Period}", HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(ApiResponse<LotteryDatum>.Success(data, "更新成功"));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(long id)
    {
        await _repo.DeleteAsync(id);
        await _logService.LogAsync(GetAdminId(), "delete", "lottery_data", id.ToString(), $"删除开奖数据", HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(ApiResponse<bool>.Success(true, "删除成功"));
    }

    [HttpPost("fetch")]
    public async Task<ActionResult<ApiResponse<int>>> FetchExternal([FromQuery] int type = 1)
    {
        var count = await _fetchService.FetchLatestDataAsync(type);
        await _logService.LogAsync(GetAdminId(), "fetch", "lottery_data", null, $"从外部API获取彩种{type}数据，新增{count}条", HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(ApiResponse<int>.Success(count, "数据获取成功"));
    }

    private long GetAdminId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        return long.TryParse(claim, out var id) ? id : 0;
    }
}
