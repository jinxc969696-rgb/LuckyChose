using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.EntityConfigurations;

public class AdminConfiguration : IEntityTypeConfiguration<Admin>
{
    public void Configure(EntityTypeBuilder<Admin> builder)
    {
        builder.ToTable("admins");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.Username).HasMaxLength(50).IsRequired().HasColumnName("username");
        builder.Property(a => a.PasswordHash).HasMaxLength(255).IsRequired().HasColumnName("password_hash");
        builder.Property(a => a.Role).HasMaxLength(20).HasDefaultValue("admin").HasColumnName("role");
        builder.Property(a => a.Status).HasColumnName("status");
        builder.Property(a => a.LastLoginIp).HasMaxLength(50).HasColumnName("last_login_ip");
        builder.Property(a => a.LastLoginAt).HasColumnName("last_login_at");
        builder.Property(a => a.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Property(a => a.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");

        builder.HasIndex(a => a.Username).IsUnique();
    }
}
