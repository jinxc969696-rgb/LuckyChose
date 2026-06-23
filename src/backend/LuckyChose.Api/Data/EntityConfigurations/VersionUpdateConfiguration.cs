using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.EntityConfigurations;

public class VersionUpdateConfiguration : IEntityTypeConfiguration<VersionUpdate>
{
    public void Configure(EntityTypeBuilder<VersionUpdate> builder)
    {
        builder.ToTable("version_updates");

        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).HasColumnName("id");
        builder.Property(v => v.Platform).HasConversion<int>().HasColumnName("platform");
        builder.Property(v => v.VersionName).HasMaxLength(20).IsRequired().HasColumnName("version_name");
        builder.Property(v => v.VersionCode).HasColumnName("version_code");
        builder.Property(v => v.DownloadUrl).HasMaxLength(500).IsRequired().HasColumnName("download_url");
        builder.Property(v => v.FileSize).HasColumnName("file_size");
        builder.Property(v => v.Md5).HasMaxLength(32).HasColumnName("md5");
        builder.Property(v => v.ForceUpdate).HasColumnName("force_update");
        builder.Property(v => v.UpdateLog).HasColumnType("text").HasColumnName("update_log");
        builder.Property(v => v.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(v => new { v.Platform, v.VersionCode });
    }
}
