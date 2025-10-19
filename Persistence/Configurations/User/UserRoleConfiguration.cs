using Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Constants;

namespace Persistence.Configurations;

internal class UserRoleConfiguration : IEntityTypeConfiguration<ApplicationUserRole>
{
    public void Configure(EntityTypeBuilder<ApplicationUserRole> builder)
    {
        builder.ToTable(TableNames.ApplicationUserRole);

        //builder.HasKey(ur => new { ur.UserId, ur.RoleId });

        //builder.HasOne<ApplicationUser>()
        //       .WithMany(u => u.ApplicationUserRoles)
        //       .HasForeignKey(ur => ur.UserId)
        //       .IsRequired();

        //builder.HasOne<ApplicationRole>()
        //       .WithMany()
        //       .HasForeignKey(ur => ur.RoleId)
        //       .IsRequired();
    }
}