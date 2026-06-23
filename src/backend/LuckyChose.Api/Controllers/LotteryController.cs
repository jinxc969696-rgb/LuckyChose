using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LuckyChose.Api.Controllers;

[ApiController]
[Route("api/lottery")]
public class LotteryController : ControllerBase
{
    private readonly ILotteryService _lotteryService;

    public LotteryController(ILotteryService lotteryService)
    {
        _lotteryService = lotteryService;
    }

    [HttpGet("history")]
    public async Task<ActionResult<ApiResponse<PagedResponse<LotteryDatum>>>> GetHistory(
        [FromQuery] int type = 1, [FromQuery] int page = 1, [FromQuery] int size = 20)
    {
        var items = await _lotteryService.GetHistoryAsync(type, page, size);
        var total = await _lotteryService.GetHistoryCountAsync(type);

        var result = new PagedResponse<LotteryDatum>
        {
            Items = items,
            Total = total,
            Page = page,
            Size = size
        };

        return Ok(ApiResponse<PagedResponse<LotteryDatum>>.Success(result));
    }

    [HttpGet("latest")]
    public async Task<ActionResult<ApiResponse<LotteryDatum?>>> GetLatest(
        [FromQuery] int type = 1)
    {
        var result = await _lotteryService.GetLatestAsync(type);
        return Ok(ApiResponse<LotteryDatum?>.Success(result));
    }

    [HttpGet("period")]
    public async Task<ActionResult<ApiResponse<LotteryDatum?>>> GetByPeriod(
        [FromQuery] int type = 1, [FromQuery] string period = "")
    {
        if (string.IsNullOrEmpty(period))
            return Ok(ApiResponse<LotteryDatum?>.Success(null, "请提供期号"));

        var result = await _lotteryService.GetByPeriodAsync(type, period);
        if (result == null)
            return Ok(ApiResponse<LotteryDatum?>.Success(null, "未找到该期数据"));

        return Ok(ApiResponse<LotteryDatum?>.Success(result));
    }
}
