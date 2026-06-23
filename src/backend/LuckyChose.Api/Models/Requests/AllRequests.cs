namespace LuckyChose.Api.Models.Requests;

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? CaptchaKey { get; set; }
    public string? CaptchaCode { get; set; }
}

public class RegisterRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? CaptchaKey { get; set; }
    public string? CaptchaCode { get; set; }
}

public class ForgotPasswordRequest
{
    public string Username { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string? CaptchaKey { get; set; }
    public string? CaptchaCode { get; set; }
}

public class ChangePasswordRequest
{
    public string OldPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class UpdateProfileRequest
{
    public string? Phone { get; set; }
    public string? Avatar { get; set; }
}

public class PredictionRequest
{
    public int LotteryType { get; set; }
    public int Count { get; set; } = 5;
}

public class LotteryDataRequest
{
    public int LotteryType { get; set; }
    public string Period { get; set; } = string.Empty;
    public DateTime DrawDate { get; set; }
    public int Red1 { get; set; }
    public int Red2 { get; set; }
    public int Red3 { get; set; }
    public int Red4 { get; set; }
    public int Red5 { get; set; }
    public int? Red6 { get; set; }
    public int Blue1 { get; set; }
    public int? Blue2 { get; set; }
    public long? SalesAmount { get; set; }
    public long? PoolAmount { get; set; }
}

public class AdminLoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class VersionRequest
{
    public int Platform { get; set; }
    public string VersionName { get; set; } = string.Empty;
    public int VersionCode { get; set; }
    public string DownloadUrl { get; set; } = string.Empty;
    public long? FileSize { get; set; }
    public string? Md5 { get; set; }
    public bool ForceUpdate { get; set; }
    public string? UpdateLog { get; set; }
}

public class ConfigRequest
{
    public string ConfigKey { get; set; } = string.Empty;
    public string ConfigValue { get; set; } = string.Empty;
    public string? Description { get; set; }
}
