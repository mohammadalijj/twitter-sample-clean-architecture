using Domain.Entities.Users;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace Persistence.Repository.User;

internal sealed class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ApplicationDbContext dbContext;

    public RefreshTokenRepository(ApplicationDbContext _dbContext)
    {
        dbContext = _dbContext;
    }

    public void Add(RefreshToken refreshToken) => dbContext.Set<RefreshToken>().Add(refreshToken);

    public void Update(RefreshToken refreshToken) => dbContext.Set<RefreshToken>().Update(refreshToken);

    public async Task<RefreshToken> GetByTokenAsync(string token, CancellationToken cancellationToken = default) =>
        await dbContext.Set<RefreshToken>()
            .FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);

    async Task<RefreshToken> IRefreshTokenRepository.GetByTokenAsync(string token) =>
        await dbContext.Set<RefreshToken>()
            .FirstOrDefaultAsync(rt => rt.Token == token && rt.IsRevoked == false);

    async Task<List<RefreshToken>> IRefreshTokenRepository.GetValidRefreshTokens(Guid userid)
    {
        return await dbContext.Set<RefreshToken>()
            .Where(f => f.IsRevoked == false &&
                   f.DateExpire >= DateTime.UtcNow)
            .ToListAsync();
    }
}
