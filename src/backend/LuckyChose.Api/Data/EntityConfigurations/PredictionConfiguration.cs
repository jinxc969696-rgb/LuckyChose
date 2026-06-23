using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.EntityConfigurations;

public class PredictionConfiguration : IEntityTypeConfiguration<Prediction>
{
    public void Configure(EntityTypeBuilder<Prediction> builder)
    {
        builder.ToTable("predictions");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.UserId).HasColumnName("user_id");
        builder.Property(p => p.Numbers).HasColumnType("json").IsRequired().HasColumnName("numbers");
        builder.Property(p => p.AlgorithmInfo).HasColumnType("json").HasColumnName("algorithm_info");
        builder.Property(p => p.LotteryType).HasConversion<int>().HasColumnName("lottery_type");
        builder.Property(p => p.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasOne(p => p.User)
            .WithMany(u => u.Predictions)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.UserId);
        builder.HasIndex(p => p.LotteryType);
        builder.HasIndex(p => p.CreatedAt);
    }
}
