using System.Security.Cryptography;
using LuckyChose.Api.Services.Interfaces;

namespace LuckyChose.Api.Services;

public class CaptchaService : ICaptchaService
{
    private static readonly Dictionary<string, (string code, DateTime expires)> _store = new();
    private static readonly SemaphoreSlim _lock = new(1, 1);

    private static readonly char[] Characters = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ".ToCharArray();

    public async Task<(string key, string imageBase64)> GenerateAsync()
    {
        var key = Guid.NewGuid().ToString("N");
        var code = GenerateCode(4);

        await _lock.WaitAsync();
        try
        {
            _store[key] = (code, DateTime.UtcNow.AddMinutes(5));
            Cleanup();
        }
        finally
        {
            _lock.Release();
        }

        var imageBase64 = GenerateSvgCaptcha(code);
        return (key, imageBase64);
    }

    public async Task<bool> ValidateAsync(string key, string code)
    {
        await _lock.WaitAsync();
        try
        {
            if (_store.TryGetValue(key, out var entry))
            {
                _store.Remove(key);
                if (entry.expires > DateTime.UtcNow &&
                    string.Equals(entry.code, code, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
        finally
        {
            _lock.Release();
        }
    }

    private static string GenerateCode(int length)
    {
        var bytes = RandomNumberGenerator.GetBytes(length);
        var chars = new char[length];
        for (int i = 0; i < length; i++)
            chars[i] = Characters[bytes[i] % Characters.Length];
        return new string(chars);
    }

    private static string GenerateSvgCaptcha(string code)
    {
        var width = 120;
        var height = 40;
        var svg = $"<svg xmlns='http://www.w3.org/2000/svg' width='{width}' height='{height}' viewBox='0 0 {width} {height}'>";
        svg += "<rect width='100%' height='100%' fill='#f0f0f0'/>";

        var rng = RandomNumberGenerator.GetBytes(4);
        for (int i = 0; i < code.Length; i++)
        {
            var x = 10 + i * 28 + rng[0] % 8;
            var y = 20 + rng[1] % 10;
            var angle = (rng[2] % 40) - 20;
            var color = $"#{rng[0] % 9:X}{rng[1] % 9:X}{rng[2] % 9:X}";
            svg += $"<text x='{x}' y='{y}' fill='{color}' font-size='22' font-weight='bold' transform='rotate({angle},{x},{y})' font-family='Arial'>{code[i]}</text>";
        }

        // Noise lines
        for (int i = 0; i < 3; i++)
        {
            var x1 = rng[0] % width;
            var y1 = rng[1] % height;
            svg += $"<line x1='{x1}' y1='{y1}' x2='{x1 + 20}' y2='{y1 + 10}' stroke='#999' stroke-width='1'/>";
        }

        svg += "</svg>";
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(svg));
    }

    private static void Cleanup()
    {
        var expired = _store.Where(kv => kv.Value.expires < DateTime.UtcNow).Select(kv => kv.Key).ToList();
        foreach (var key in expired)
            _store.Remove(key);
    }
}
