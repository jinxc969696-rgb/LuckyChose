using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.EntityConfigurations;

public class CaptchaRecordConfiguration : IEntityTypeConfiguration<CaptchaRecord>
{
    public void Configure(EntityTypeBuilder<CaptchaRecord> builder)
    {
        builder.ToTable("captcha_records");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.CaptchaKey).HasMaxLength(64).IsRequired().HasColumnName("captcha_key");
        builder.Property(c => c.CaptchaType).HasConversion<int>().HasColumnName("captcha_type");
        builder.Property(c => c.Code).HasMaxLength(10).IsRequired().HasColumnName("code");
        builder.Property(c => c.ExpiresAt).HasColumnName("expires_at");
        builder.Property(c => c.IsUsed).HasColumnName("is_used");
        builder.Property(c => c.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(c => c.CaptchaKey).IsUnique();
        builder.HasIndex(c => c.ExpiresAt);
    }
}
