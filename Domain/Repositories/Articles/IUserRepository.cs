using Domain.Entities.Users;
using Domain.ValueObjects;
using Microsoft.AspNetCore.Identity;

namespace Domain.Repositories;

public interface IUserRepository
{
    Task<ApplicationUser> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ApplicationUser> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<ApplicationUser> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<bool> CheckPasswordAsync(ApplicationUser user, string password, CancellationToken cancellationToken = default);

    //Task<ApplicationUser?> GetByForgetEmailTokenAsync(string emailedToken, CancellationToken cancellationToken);
    Task<ApplicationUser> GetByConfirmEmailTokenAsync(ApplicationUser user, string confEmailedToken, CancellationToken cancellationToken);

    Task<bool> IsEmailUniqueAsync(Email email, CancellationToken cancellationToken = default);
    Task<bool> IsUsernameUniqueAsync(string username, CancellationToken cancellationToken = default);

    Task<IdentityResult> Add(ApplicationUser member, string password);

    void Update(ApplicationUser member);
    //todo : refresh token

}
