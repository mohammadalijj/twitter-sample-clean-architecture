using Domain.Entities.Twitter;
using Domain.Repositories;
using Domain.Repositories.Twitter;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace Persistence.Repository.Twitter;

internal sealed class PostsRepository : IPostRepository
{
    private readonly ApplicationDbContext dbContext;

    public PostsRepository(ApplicationDbContext _dbContext)
    {
        dbContext = _dbContext;
    }

    public void Add(Post entity) =>
        dbContext.Set<Post>().Add(entity);

    public void Update(Post entity) =>
        dbContext.Set<Post>().Update(entity);

    public async Task<Post> GetById(Guid id) =>
        await dbContext.Set<Post>()
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == id);




    public async Task<List<Post>> GetByFollowedUserId(List<string> followedUserIds)
    {
        return await dbContext.Set<Post>()
            .Include(p => p.User)
            .Where(p => followedUserIds.Contains(p.UserId))
            .OrderByDescending(p => p.CreatedAt)
            
            .ToListAsync();

    }

}
