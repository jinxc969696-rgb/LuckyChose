using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.EntityConfigurations;

public class LotteryDatumConfiguration : IEntityTypeConfiguration<LotteryDatum>
{
    public void Configure(EntityTypeBuilder<LotteryDatum> builder)
    {
        builder.ToTable("lottery_data");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Period).HasMaxLength(20).IsRequired().HasColumnName("period");
        builder.Property(d => d.LotteryType).HasConversion<int>().HasColumnName("lottery_type");
        builder.Property(d => d.DrawDate).IsRequired().HasColumnName("draw_date");
        builder.Property(d => d.Red1).HasColumnName("red_1");
        builder.Property(d => d.Red2).HasColumnName("red_2");
        builder.Property(d => d.Red3).HasColumnName("red_3");
        builder.Property(d => d.Red4).HasColumnName("red_4");
        builder.Property(d => d.Red5).HasColumnName("red_5");
        builder.Property(d => d.Red6).HasColumnName("red_6");
        builder.Property(d => d.Blue1).HasColumnName("blue_1");
        builder.Property(d => d.Blue2).HasColumnName("blue_2");
        builder.Property(d => d.SalesAmount).HasColumnName("sales_amount");
        builder.Property(d => d.PoolAmount).HasColumnName("pool_amount");
        builder.Property(d => d.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(d => new { d.LotteryType, d.Period }).IsUnique();
        builder.HasIndex(d => d.DrawDate);
        builder.HasIndex(d => d.LotteryType);
    }
}
