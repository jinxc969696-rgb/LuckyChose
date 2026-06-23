using Microsoft.EntityFrameworkCore;
using LuckyChose.Api.Models.Entities;
using LuckyChose.Api.Data.EntityConfigurations;

namespace LuckyChose.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<LotteryDatum> LotteryData => Set<LotteryDatum>();
    public DbSet<Prediction> Predictions => Set<Prediction>();
    public DbSet<UserFavorite> UserFavorites => Set<UserFavorite>();
    public DbSet<SystemConfig> SystemConfigs => Set<SystemConfig>();
    public DbSet<VersionUpdate> VersionUpdates => Set<VersionUpdate>();
    public DbSet<OperationLog> OperationLogs => Set<OperationLog>();
    public DbSet<CaptchaRecord> CaptchaRecords => Set<CaptchaRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new AdminConfiguration());
        modelBuilder.ApplyConfiguration(new LotteryDatumConfiguration());
        modelBuilder.ApplyConfiguration(new PredictionConfiguration());
        modelBuilder.ApplyConfiguration(new UserFavoriteConfiguration());
        modelBuilder.ApplyConfiguration(new SystemConfigConfiguration());
        modelBuilder.ApplyConfiguration(new VersionUpdateConfiguration());
        modelBuilder.ApplyConfiguration(new OperationLogConfiguration());
        modelBuilder.ApplyConfiguration(new CaptchaRecordConfiguration());
    }
}
