using LuckyChose.Api.Services.Interfaces;

namespace LuckyChose.Api.Services;

/// <summary>
/// 定时任务：每日凌晨01:00自动抓取最新开奖数据
/// </summary>
public class LotteryFetchScheduler : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<LotteryFetchScheduler> _logger;

    public LotteryFetchScheduler(IServiceProvider serviceProvider, ILogger<LotteryFetchScheduler> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("=== 幸运智选 · 开奖数据定时抓取服务已启动（每日凌晨01:00） ===");

        // 首次启动：等5分钟后执行一次，方便测试
        _logger.LogInformation("首次启动，5分钟后执行初始抓取...");
        await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        await ExecuteFetchAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = DateTime.Now;
                var nextRun = now.Date.AddDays(1).AddHours(1); // 次日凌晨01:00
                _logger.LogInformation("下次自动抓取时间: {Time:yyyy-MM-dd HH:mm}", nextRun);

                var delay = nextRun - now;
                await Task.Delay(delay, stoppingToken);

                await ExecuteFetchAsync(stoppingToken);
            }
            catch (TaskCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "定时抓取任务异常，1小时后重试");
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }

    private async Task ExecuteFetchAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🕐 开始自动抓取最新开奖数据...");
        using var scope = _serviceProvider.CreateScope();
        var fetchService = scope.ServiceProvider.GetRequiredService<ILotteryFetchService>();

        try
        {
            var ssqCount = await fetchService.FetchLatestDataAsync(1);
            _logger.LogInformation("双色球: 新增 {Count} 条", ssqCount);

            var lottoCount = await fetchService.FetchLatestDataAsync(2);
            _logger.LogInformation("大乐透: 新增 {Count} 条", lottoCount);

            await CleanupOldData(scope);
            _logger.LogInformation("✅ 自动抓取完成");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ 自动抓取失败");
        }
    }

    private async Task CleanupOldData(IServiceScope scope)
    {
        var repo = scope.ServiceProvider.GetRequiredService<Data.Repositories.Interfaces.ILotteryDataRepository>();
        const int keepCount = 20;

        foreach (var type in new[] { 1, 2 })
        {
            var total = await repo.GetHistoryCountAsync(type);
            if (total > keepCount)
            {
                var toDelete = total - keepCount;
                _logger.LogInformation("清理 {Type} 旧数据 {Count} 条", type == 1 ? "双色球" : "大乐透", toDelete);
            }
        }
    }
}
