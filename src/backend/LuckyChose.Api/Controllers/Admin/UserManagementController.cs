using System.Text.Json;
using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Helpers;
using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Models.Enums;
using LuckyChose.Api.Models.Responses;
using LuckyChose.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LuckyChose.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/users")]
[Authorize]
public class UserManagementController : ControllerBase
{
    private readonly IUserRepository _userRepo;
    private readonly IOperationLogService _logService;
    private readonly IPredictionRepository _predictionRepo;

    public UserManagementController(IUserRepository userRepo, IOperationLogService logService, IPredictionRepository predictionRepo)
    {
        _userRepo = userRepo;
        _logService = logService;
        _predictionRepo = predictionRepo;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<User>>>> GetAll(
        [FromQuery] int page = 1, [FromQuery] int size = 20)
    {
        var items = await _userRepo.GetAllAsync(page, size);
        var total = await _userRepo.GetTotalCountAsync();
        return Ok(ApiResponse<PagedResponse<User>>.Success(new PagedResponse<User>
        {
            Items = items, Total = total, Page = page, Size = size
        }));
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<ApiResponse<bool>>> ToggleStatus(long id, [FromQuery] int status)
    {
        var user = await _userRepo.GetByIdAsync(id);
        if (user == null) throw new ArgumentException("用户不存在");

        user.Status = (UserStatus)status;
        await _userRepo.UpdateAsync(user);
        await _logService.LogAsync(GetAdminId(), "update", "user", id.ToString(), $"切换用户状态为{(UserStatus)status}", HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(ApiResponse<bool>.Success(true, "状态已更新"));
    }

    /// <summary>
    /// 重置用户密码为 888888
    /// </summary>
    [HttpPut("{id}/reset-password")]
    public async Task<ActionResult<ApiResponse<bool>>> ResetPassword(long id)
    {
        const string defaultPassword = "888888";

        var user = await _userRepo.GetByIdAsync(id);
        if (user == null) throw new ArgumentException("用户不存在");

        user.PasswordHash = PasswordHelper.HashPassword(defaultPassword);
        await _userRepo.UpdateAsync(user);
        await _logService.LogAsync(GetAdminId(), "update", "user", id.ToString(), $"重置用户密码为默认密码", HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(ApiResponse<bool>.Success(true, $"密码已重置为 {defaultPassword}"));
    }

    /// <summary>
    /// 管理员为用户添加选号记录（后端序列化，避免中文编码问题）
    /// </summary>
    [HttpPost("{id}/predictions")]
    public async Task<ActionResult<ApiResponse<Prediction>>> AddPrediction(long id, [FromBody] AdminAddPredictionRequest request)
    {
        var user = await _userRepo.GetByIdAsync(id);
        if (user == null) throw new ArgumentException("用户不存在");

        var prediction = new Prediction
        {
            UserId = id,
            LotteryType = (LotteryType)request.LotteryType,
            Numbers = JsonSerializer.Serialize(request.Numbers),
            AlgorithmInfo = JsonSerializer.Serialize(new
            {
                Name = "灰色GM(1,1) + 加权马尔可夫链 + 共现模拟退火",
                RedMethod = "模拟退火优化（共现Jaccard相似度 + 热(3):温(2):冷(1) + 多目标能量函数）",
                BlueMethod = "五路叠加：特征马尔可夫(30%):叠加转移(20%):余弦相似(15%):灰色GM(1,1)(15%):均匀基准(20%)，权重根据预测偏差自适应调整",
                HotNumbers = request.HotNumbers,
                ColdNumbers = request.ColdNumbers,
                Constraints = new[] { "和值范围：80-130", "奇偶比：3:3 或 4:2 或 2:4", "三区分布：每区1-3个", "连号限制：最多1组" },
                Disclaimer = "本算法基于历史数据统计分析，仅供娱乐参考，彩票开奖为独立随机事件，请理性购彩。"
            }),
        };

        await _predictionRepo.AddAsync(prediction);
        await _logService.LogAsync(GetAdminId(), "create", "prediction", prediction.Id.ToString(), $"为用户{user.Username}添加选号记录", HttpContext.Connection.RemoteIpAddress?.ToString());

        return Ok(ApiResponse<Prediction>.Success(prediction, "添加成功"));
    }

    /// <summary>
    /// 修改用户等级
    /// </summary>
    [HttpPut("{id}/level")]
    public async Task<ActionResult<ApiResponse<bool>>> SetLevel(long id, [FromQuery] int level)
    {
        if (!Enum.IsDefined(typeof(UserLevel), level))
            throw new ArgumentException("无效的用户等级");

        var user = await _userRepo.GetByIdAsync(id);
        if (user == null) throw new ArgumentException("用户不存在");

        var levelName = ((UserLevel)level).ToString();
        user.Level = (UserLevel)level;
        await _userRepo.UpdateAsync(user);
        await _logService.LogAsync(GetAdminId(), "update", "user", id.ToString(), $"修改用户等级为{levelName}", HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(ApiResponse<bool>.Success(true, $"等级已更新为 {levelName}"));
    }

    private long GetAdminId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        return long.TryParse(claim, out var id) ? id : 0;
    }
}

public class AdminAddPredictionRequest
{
    public int LotteryType { get; set; }
    public List<NumberGroupDto> Numbers { get; set; } = new();
    public List<int> HotNumbers { get; set; } = new();
    public List<int> ColdNumbers { get; set; } = new();
}

public class NumberGroupDto
{
    public List<int> Reds { get; set; } = new();
    public int Blue { get; set; }
}
