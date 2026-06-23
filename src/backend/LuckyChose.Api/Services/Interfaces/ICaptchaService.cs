namespace LuckyChose.Api.Services.Interfaces;

public interface ICaptchaService
{
    Task<(string key, string imageBase64)> GenerateAsync();
    Task<bool> ValidateAsync(string key, string code);
}
