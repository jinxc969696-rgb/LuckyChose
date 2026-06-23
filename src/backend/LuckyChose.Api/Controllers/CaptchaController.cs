using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LuckyChose.Api.Controllers;

[ApiController]
[Route("api/captcha")]
public class CaptchaController : ControllerBase
{
    private readonly ICaptchaService _captchaService;

    public CaptchaController(ICaptchaService captchaService)
    {
        _captchaService = captchaService;
    }

    [HttpGet("generate")]
    public async Task<ActionResult<ApiResponse<object>>> Generate()
    {
        var (key, imageBase64) = await _captchaService.GenerateAsync();
        return Ok(ApiResponse<object>.Success(new { key, image = imageBase64 }));
    }
}
