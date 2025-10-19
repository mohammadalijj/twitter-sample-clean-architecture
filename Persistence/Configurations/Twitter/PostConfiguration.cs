using Domain.Entities.Twitter;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Configurations.Twitter;

internal sealed class FollowConfiguration : IEntityTypeConfiguration<Follow>
{
    public void Configure(EntityTypeBuilder<Follow> builder)
    {
        builder.ToTable(TableNames.Follow);

        // 🔑 Primary Key
        builder.HasKey(f => f.Id);

        // 🧩 Properties
        builder.Property(f => f.FromUserId)
            .IsRequired()
            .HasMaxLength(450); // چون ApplicationUser.Id معمولاً string nvarchar(450)

        builder.Property(f => f.FollowedUserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(f => f.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        // ⚠️ جلوگیری از اینکه یک کاربر خودش را فالو کند یا دو بار یک کاربر را فالو کند
        builder.HasIndex(f => new { f.FromUserId, f.FollowedUserId })
            .IsUnique();

        builder.HasOne(f => f.FromUser)
            .WithMany() 
            .HasForeignKey(f => f.FromUserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(f => f.FollowedUser)
            .WithMany()
            .HasForeignKey(f => f.FollowedUserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }
}
internal sealed class PostConfiguration : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {
        {
            builder.ToTable(TableNames.Post);

            builder.HasKey(rt => rt.Id);
            // 🧩 Properties
            builder.Property(p => p.UserId)
                .IsRequired()
                .HasMaxLength(450); // چون در ASP.NET Identity کلید کاربر معمولاً string 450 است

            builder.Property(p => p.Text)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(p => p.ImageUrl)
                .HasMaxLength(500);

            builder.Property(p => p.LikeCount)
                .HasDefaultValue(0)
                .IsRequired();

            builder.Property(p => p.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .IsRequired();

            builder.HasOne(p => p.User)
                .WithMany() 
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(p => p.UserId);
            builder.HasIndex(p => p.CreatedAt);
        }
}


