namespace LuckyChose.Api.Models.Responses;

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public long ExpiresIn { get; set; }
    public UserInfo User { get; set; } = new();
}

public class UserInfo
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Avatar { get; set; }
    public DateTime CreatedAt { get; set; }
}
