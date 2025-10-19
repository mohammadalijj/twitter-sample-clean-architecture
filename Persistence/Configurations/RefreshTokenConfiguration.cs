using Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Constants;

namespace Persistence.Configurations;

internal class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable(TableNames.RefreshTokens);

        // کلید اصلی
        builder.HasKey(rt => rt.Id);

        // تنظیمات مربوط به Token
        builder.Property(rt => rt.Token)
            .IsRequired()
            .HasMaxLength(500);

        // تنظیمات مربوط به JwtId
        builder.Property(rt => rt.JwtId)
            .IsRequired()
            .HasMaxLength(100);

        // مقدار پیش‌فرض برای IsRevoked
        builder.Property(rt => rt.IsRevoked)
            .HasDefaultValue(false);

        // تنظیمات مربوط به DateAdded
        builder.Property(rt => rt.DateAdded)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        // تنظیمات مربوط به DateExpire
        builder.Property(rt => rt.DateExpire)
            .IsRequired();

        // رابطه‌ی یک به چند با User
        builder.HasOne(rt => rt.User)
            .WithMany()
            .HasForeignKey(rt => rt.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.NoAction);
    }
}
