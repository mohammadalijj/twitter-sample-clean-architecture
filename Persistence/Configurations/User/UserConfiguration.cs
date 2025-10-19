using Domain.Entities.Users;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Constants;

namespace Persistence.Configurations.User;

internal sealed class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.ToTable(TableNames.ApplicationUser);

        builder.HasKey(f => f.Id);

        builder.HasIndex(u => u.UserName)
       .IsUnique()
       .HasDatabaseName("IX_ApplicationUser_UserName");

        builder.Property(u => u.Email)
            .HasConversion(
                email => email.Value, // ذخیره مقدار داخلی Email (string) در دیتابیس
                value => Email.Create(value).Value) // تبدیل رشته دیتابیس به Value Object
            .HasColumnName("Email") // نام ستون در دیتابیس
            .HasMaxLength(256) // حداکثر طول رشته ایمیل
            .IsRequired(); // این فیلد اجباری است

        builder.Property(u => u.RegistredAt)
            .IsRequired()
            .HasDefaultValueSql("GETDATE()"); // مقدار پیش‌فرض برای تاریخ ثبت‌نام
    }
}
