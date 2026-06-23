using System.Text;
using LuckyChose.Api.Algorithms;
using LuckyChose.Api.Algorithms.Interfaces;
using LuckyChose.Api.Algorithms.Parameters;
using LuckyChose.Api.Algorithms.Frequency;
using LuckyChose.Api.Algorithms.GreyModel;
using LuckyChose.Api.Algorithms.MarkovChain;
using LuckyChose.Api.Data;
using LuckyChose.Api.Data.Repositories;
using LuckyChose.Api.Data.Repositories.Interfaces;
using LuckyChose.Api.Helpers;
using LuckyChose.Api.Middleware;
using LuckyChose.Api.Services;
using LuckyChose.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ========== Database ==========
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// ========== JWT Authentication ==========
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["Secret"] ?? "LuckyChose_JWT_Secret_Key_2024_!@#$%^&*()_SuperSecure_Key_256_Bits_Long";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.FromMinutes(5)
    };
});

builder.Services.AddAuthorization();

// ========== CORS ==========
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ========== Controllers & Swagger ==========
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "幸运智选 API",
        Version = "v1",
        Description = "幸运智选 (LuckyChose) 彩票预测系统后端 API"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "请输入 JWT Token（格式：Bearer your_token_here）"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ========== DI Registrations ==========
// Helpers
builder.Services.AddSingleton<JwtHelper>();

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ILotteryDataRepository, LotteryDataRepository>();
builder.Services.AddScoped<IPredictionRepository, PredictionRepository>();
builder.Services.AddScoped<IVersionRepository, VersionRepository>();
builder.Services.AddScoped<IOperationLogRepository, OperationLogRepository>();
builder.Services.AddScoped<AdminRepository>();
builder.Services.AddScoped<IAdminRepository>(sp => sp.GetRequiredService<AdminRepository>());

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILotteryService, LotteryService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICaptchaService, CaptchaService>();
builder.Services.AddScoped<IOperationLogService, OperationLogService>();
builder.Services.AddScoped<IVersionService, VersionService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IConfigService, ConfigService>();
builder.Services.AddScoped<ILotteryFetchService, LotteryFetchService>();
builder.Services.AddHttpClient<ILotteryFetchService, LotteryFetchService>();
builder.Services.AddHostedService<LotteryFetchScheduler>();

// Algorithm services
builder.Services.AddScoped<ILotteryParameterProvider, SsqParameterProvider>();
builder.Services.AddScoped<ILotteryParameterProvider, LottoParameterProvider>();
builder.Services.AddScoped<IGreyPredictor, Gm11Predictor>();
builder.Services.AddScoped<IBlueBallPredictor, EnhancedBluePredictor>();
builder.Services.AddScoped<IRedBallGenerator, RedBallGenerator>();
builder.Services.AddScoped<PredictionOrchestrator>();
builder.Services.AddScoped<IPredictionService, PredictionService>();

var app = builder.Build();

// ========== Middleware Pipeline ==========
app.UseMiddleware<ExceptionMiddleware>();
app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "幸运智选 API v1");
    });
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Auto-apply migrations on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        db.Database.EnsureCreated();
        Console.WriteLine("Database initialized successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database initialization skipped: {ex.Message}");
    }
}

Console.WriteLine("===================================");
Console.WriteLine("  幸运智选 (LuckyChose) API Server  ");
Console.WriteLine($"  Running on: http://localhost:5000");
Console.WriteLine($"  Swagger:    http://localhost:5000/swagger");
Console.WriteLine("===================================");

app.Run();
