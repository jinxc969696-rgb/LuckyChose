using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.EntityConfigurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");
        builder.Property(u => u.Username).HasMaxLength(50).IsRequired().HasColumnName("username");
        builder.Property(u => u.PasswordHash).HasMaxLength(255).IsRequired().HasColumnName("password_hash");
        builder.Property(u => u.Phone).HasMaxLength(20).HasColumnName("phone");
        builder.Property(u => u.Avatar).HasMaxLength(500).HasColumnName("avatar");
        builder.Property(u => u.Status).HasConversion<int>().HasColumnName("status");
        builder.Property(u => u.Level).HasConversion<int>().HasColumnName("level");
        builder.Property(u => u.LastLoginIp).HasMaxLength(50).HasColumnName("last_login_ip");
        builder.Property(u => u.LastLoginAt).HasColumnName("last_login_at");
        builder.Property(u => u.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Property(u => u.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");

        builder.HasIndex(u => u.Username).IsUnique();
        builder.HasIndex(u => u.Status);
        builder.HasIndex(u => u.CreatedAt);
    }
}
