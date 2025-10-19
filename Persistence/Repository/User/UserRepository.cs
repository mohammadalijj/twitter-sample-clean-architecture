using Domain.Entities.Users;
using Domain.Errors;
using Domain.Repositories;
using Domain.ValueObjects;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using static Domain.Errors.DomainErrors;

namespace Persistence.Repository.User;

internal sealed class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext dbContext;
    private readonly UserManager<ApplicationUser> userManager;
    private readonly RoleManager<ApplicationRole> roleManager;

    public UserRepository(ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager)
    {
        this.dbContext = dbContext;
        this.userManager = userManager;
        this.roleManager = roleManager;
    }

    public async Task<IdentityResult> Add(ApplicationUser user, string password)
    {
        IdentityResult res = await userManager.CreateAsync(user, password);
        return res;
    }

    //public async Task<List<ApplicationUser>> GetAsync(CancellationToken cancellationToken = default)

    public async Task<ApplicationUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => await userManager.FindByIdAsync(id.ToString());

    public async Task<bool> IsEmailUniqueAsync(Domain.ValueObjects.Email email, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(email.Value);
        return user == null;
    }


    public async Task<bool> IsUsernameUniqueAsync(string username, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByNameAsync(username);
        return user == null;
    }

    async Task<bool> IUserRepository.CheckPasswordAsync(ApplicationUser user, string password, CancellationToken cancellationToken)
    {
        var ret = await userManager.CheckPasswordAsync(user, password);
        return ret;
    }



    async Task<ApplicationUser?> IUserRepository.GetByConfirmEmailTokenAsync(ApplicationUser user, string confEmailedToken, CancellationToken cancellationToken)
    {
        var result = await userManager.ConfirmEmailAsync(user, confEmailedToken);

        if (result.Succeeded)
        {
            return user;
        }
        return null;
    }/* await dbContext.Set<ApplicationUser>().FirstOrDefaultAsync(f => f.EmailConfirmToken.Equals(confEmailedToken), cancellationToken);
*/
    async Task<ApplicationUser?> IUserRepository.GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await userManager.FindByEmailAsync(email);
    }

    //async Task<ApplicationUser?> IUserRepository.GetByForgetEmailTokenAsync(ApplicationUser user, string emailedToken, CancellationToken cancellationToken)
    //{
    //    var result = await userManager.CheckPasswordAsync(user, emailedToken);
    //}

    //async Task<ApplicationUser?> IUserRepository.GetByUsernamePasswordAsync(string username, string password, CancellationToken cancellationToken) =>
    //    await dbContext.Set<ApplicationUser>().FirstOrDefaultAsync(f => f.UserName.Equals(username) && f.PasswordHash.Equals(password), cancellationToken);

    async Task<ApplicationUser?> IUserRepository.GetByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        var ret = await userManager.FindByNameAsync(username);
        return ret;
    }


    void IUserRepository.Update(ApplicationUser user) => dbContext.Set<ApplicationUser>().Update(user);


    public async Task<ApplicationUser?> AuthenticateAdminAsync(string username, string password, CancellationToken cancellationToken = default)
    {

        var user = await userManager.FindByIdAsync("cb194a07-31f7-4fe1-9d93-7363e3f50225");

        if (user == null)
            return null;

        var isPasswordValid = await userManager.CheckPasswordAsync(user, password);
        if (!isPasswordValid)
            return null;

        //var isAdmin = await userManager.IsInRoleAsync(user, "admin");
        //if (!isAdmin)
        //    return null;

        return user;
    }

}
