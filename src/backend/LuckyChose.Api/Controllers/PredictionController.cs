using System.Security.Claims;
using LuckyChose.Api.Models.Requests;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LuckyChose.Api.Controllers;

[ApiController]
[Route("api/prediction")]
[Authorize]
public class PredictionController : ControllerBase
{
    private readonly IPredictionService _predictionService;

    public PredictionController(IPredictionService predictionService)
    {
        _predictionService = predictionService;
    }

    private long GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? User.FindFirst("userId")?.Value;
        return long.Parse(claim ?? "0");
    }

    [HttpPost("generate")]
    public async Task<ActionResult<ApiResponse<PredictionResponse>>> Generate(
        [FromBody] PredictionRequest request)
    {
        var result = await _predictionService.GeneratePredictionAsync(
            GetUserId(), request.LotteryType, request.Count);
        return Ok(ApiResponse<PredictionResponse>.Success(result));
    }

    [HttpGet("history")]
    public async Task<ActionResult<ApiResponse<PagedResponse<PredictionResponse>>>> GetHistory(
        [FromQuery] int page = 1, [FromQuery] int size = 20)
    {
        var items = await _predictionService.GetHistoryAsync(GetUserId(), page, size);
        var total = await _predictionService.GetHistoryCountAsync(GetUserId());

        var result = new PagedResponse<PredictionResponse>
        {
            Items = items,
            Total = total,
            Page = page,
            Size = size
        };

        return Ok(ApiResponse<PagedResponse<PredictionResponse>>.Success(result));
    }

    [HttpGet("remaining")]
    public async Task<ActionResult<ApiResponse<int>>> GetRemainingCount()
    {
        var remaining = await _predictionService.GetTodayRemainingCountAsync(GetUserId());
        return Ok(ApiResponse<int>.Success(remaining));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(long id)
    {
        await _predictionService.DeleteAsync(id, GetUserId());
        return Ok(ApiResponse<bool>.Success(true, "删除成功"));
    }
}
