using System.Text;
using System.Text.RegularExpressions;
using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Models.Enums;
using LuckyChose.Api.Services.Interfaces;

namespace LuckyChose.Api.Services;

public class LotteryFetchService : ILotteryFetchService
{
    private readonly ILotteryDataRepository _repo;
    private readonly HttpClient _httpClient;
    private readonly ILogger<LotteryFetchService> _logger;

    public LotteryFetchService(ILotteryDataRepository repo, HttpClient httpClient, ILogger<LotteryFetchService> logger)
    {
        _repo = repo;
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<int> FetchLatestDataAsync(int lotteryType)
    {
        var name = lotteryType == 1 ? "双色球" : "大乐透";
        int added = 0;

        // 只用一个可靠的数据源：500.com 历史数据页面
        added = await FetchFrom500Async(lotteryType);
        if (added > 0) return added;

        _logger.LogWarning("【{Name}】无法获取数据", name);
        return 0;
    }

    /// <summary>
    /// 从 500.com 抓取（稳定、免费、页面编码UTF-8）
    /// </summary>
    private async Task<int> FetchFrom500Async(int lotteryType)
    {
        var name = lotteryType == 1 ? "ssq" : "dlt";
        var url = lotteryType == 1
            ? "http://datachart.500.com/ssq/history/newinc/history.php?start=25001&end=25999"
            : "http://datachart.500.com/dlt/history/newinc/history.php?start=25001&end=25999";

        try
        {
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync();

            return await Parse500Html(html, lotteryType, name);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("500.com 连接失败: {Msg}", ex.Message);
            return 0;
        }
    }

    private async Task<int> Parse500Html(string html, int lotteryType, string name)
    {
        int added = 0;
        var isSsq = lotteryType == 1;

        // 500.com 表格行格式：<tr class="t_tr1"> 包含期号和号码
        // 双色球: 期号, 红1-6, 蓝1, 销售额, 奖池...
        // 大乐透: 期号, 前1-5, 后1-2, 销售额, 奖池...

        // 匹配每一行数据
        var rowPattern = @"<tr\s+class=""t_tr1""[^>]*>(.*?)</tr>";
        var rowMatches = Regex.Matches(html, rowPattern, RegexOptions.Singleline);

        if (rowMatches.Count == 0)
        {
            _logger.LogWarning("500.com 未找到数据行");
            return 0;
        }

        foreach (Match rowMatch in rowMatches)
        {
            try
            {
                var rowHtml = rowMatch.Groups[1].Value;

                // 提取所有 <td> 内容
                var tdMatches = Regex.Matches(rowHtml, @"<td[^>]*>(.*?)</td>");
                var cells = tdMatches.Select(m => m.Groups[1].Value.Trim()).ToArray();

                if (cells.Length < 7) continue;

                // 第一期号：格式 2026069
                var period = ExtractCleanNumber(cells[0]);
                if (string.IsNullOrEmpty(period) || period.Length < 7) continue;

                if (await _repo.ExistsAsync(lotteryType, period)) continue;

                // 提取号码
                var frontCount = isSsq ? 6 : 5;
                var backCount = isSsq ? 1 : 2;

                // 双色球: 第2-7个td是红球1-6, 第8个是蓝球
                // 大乐透: 第2-6个td是前区1-5, 第7-8是后区1-2
                var startIdx = 1; // 跳过第1个（期号）
                var frontNums = new List<int>();
                var backNums = new List<int>();

                for (int i = 0; i < frontCount && startIdx + i < cells.Length; i++)
                {
                    var n = ParseInt(cells[startIdx + i]);
                    if (n > 0) frontNums.Add(n);
                }

                for (int i = 0; i < backCount && startIdx + frontCount + i < cells.Length; i++)
                {
                    var n = ParseInt(cells[startIdx + frontCount + i]);
                    if (n > 0) backNums.Add(n);
                }

                if (frontNums.Count < frontCount || backNums.Count < backCount) continue;

                frontNums.Sort();
                backNums.Sort();

                var data = new LotteryDatum
                {
                    LotteryType = (LotteryType)lotteryType,
                    Period = period,
                    DrawDate = DateTime.UtcNow,
                    Red1 = frontNums[0], Red2 = frontNums[1], Red3 = frontNums[2],
                    Red4 = frontNums[3], Red5 = frontNums[4],
                    Red6 = isSsq ? frontNums[5] : null,
                    Blue1 = backNums[0],
                    Blue2 = backNums.Count > 1 ? backNums[1] : null,
                };

                await _repo.AddAsync(data);
                _logger.LogInformation("  ✓ {Name} {Period}: {R} + {B}", name, period,
                    string.Join(",", frontNums), string.Join(",", backNums));
                added++;
            }
            catch (Exception ex)
            {
                _logger.LogWarning("解析行失败: {Msg}", ex.Message);
            }
        }

        return added;
    }

    private static string ExtractCleanNumber(string raw)
    {
        var m = Regex.Match(raw, @"(\d{7,8})");
        return m.Success ? m.Groups[1].Value : "";
    }

    private static int ParseInt(string raw)
    {
        var m = Regex.Match(raw, @"(\d{1,2})");
        return m.Success && int.TryParse(m.Groups[1].Value, out var n) ? n : 0;
    }
}
