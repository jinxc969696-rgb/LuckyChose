using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.EntityConfigurations;

public class OperationLogConfiguration : IEntityTypeConfiguration<OperationLog>
{
    public void Configure(EntityTypeBuilder<OperationLog> builder)
    {
        builder.ToTable("operation_logs");

        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasColumnName("id");
        builder.Property(l => l.AdminId).HasColumnName("admin_id");
        builder.Property(l => l.Action).HasMaxLength(50).IsRequired().HasColumnName("action");
        builder.Property(l => l.TargetType).HasMaxLength(50).HasColumnName("target_type");
        builder.Property(l => l.TargetId).HasMaxLength(50).HasColumnName("target_id");
        builder.Property(l => l.Detail).HasColumnType("text").HasColumnName("detail");
        builder.Property(l => l.IpAddress).HasMaxLength(50).HasColumnName("ip_address");
        builder.Property(l => l.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasOne(l => l.Admin)
            .WithMany(a => a.OperationLogs)
            .HasForeignKey(l => l.AdminId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(l => l.AdminId);
        builder.HasIndex(l => l.Action);
        builder.HasIndex(l => l.CreatedAt);
    }
}
