using Domain.Entities.Users;

namespace Domain.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken> GetByTokenAsync(string token);
    Task<List<RefreshToken>> GetValidRefreshTokens(Guid userid);
    void Add(RefreshToken refreshToken);
    void Update(RefreshToken refreshToken);
}
