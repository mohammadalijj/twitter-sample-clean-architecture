using Domain.Entities.Twitter;

namespace Domain.Repositories.Twitter;
//todo : be nazaram inja ha niyaz be moratab kari darim
public interface IPostRepository : IGenericRepository<Post>
{
    //refactor
    Task<List<Post>> GetByFollowedUserId(List<string> followedUserIds);
}
public interface IFollowRepository : IGenericRepository<Follow>
{
    Task<List<Follow>> GetFollowersByUserId(Guid id);
    Task<bool> IsFollowerExist(Guid userid, Guid followerId);
    void Remove(Guid id);
}
