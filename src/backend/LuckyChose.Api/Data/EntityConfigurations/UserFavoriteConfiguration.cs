using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.EntityConfigurations;

public class UserFavoriteConfiguration : IEntityTypeConfiguration<UserFavorite>
{
    public void Configure(EntityTypeBuilder<UserFavorite> builder)
    {
        builder.ToTable("user_favorites");

        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).HasColumnName("id");
        builder.Property(f => f.UserId).HasColumnName("user_id");
        builder.Property(f => f.Numbers).HasColumnType("json").IsRequired().HasColumnName("numbers");
        builder.Property(f => f.LotteryType).HasConversion<int>().HasColumnName("lottery_type");
        builder.Property(f => f.Note).HasMaxLength(200).HasColumnName("note");
        builder.Property(f => f.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasOne(f => f.User)
            .WithMany(u => u.Favorites)
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(f => f.UserId);
    }
}
