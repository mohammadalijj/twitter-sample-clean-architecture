using Domain.Entities.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

//public sealed class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
public sealed class ApplicationDbContext : DbContext
{
    public DbSet<ApplicationRole> Roles { get; set; }
    public DbSet<IdentityUserClaim<string>> UserClaims { get; set; }
    public DbSet<IdentityUserRole<string>> UserRoles { get; set; }
    public DbSet<IdentityUserLogin<string>> UserLogins { get; set; }
    public DbSet<IdentityRoleClaim<string>> RoleClaims { get; set; }
    public DbSet<IdentityUserToken<string>> UserTokens { get; set; }
    public ApplicationDbContext(DbContextOptions options)
    : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //modelBuilder.Ignore<IdentityUserRole<string>>();

        modelBuilder.Entity<IdentityUserClaim<string>>(b => b.HasKey(uc => uc.Id));
        modelBuilder.Entity<IdentityUserRole<string>>(b => b.HasKey(ur => new { ur.UserId, ur.RoleId }));
        modelBuilder.Entity<IdentityUserLogin<string>>(b => b.HasKey(l => new { l.LoginProvider, l.ProviderKey }));
        modelBuilder.Entity<IdentityRoleClaim<string>>(b => b.HasKey(rc => rc.Id));
        modelBuilder.Entity<IdentityUserToken<string>>(b => b.HasKey(t => new { t.UserId, t.LoginProvider, t.Name }));




        modelBuilder.ApplyConfigurationsFromAssembly(AssemblyReference.Assembly);
    }
}
