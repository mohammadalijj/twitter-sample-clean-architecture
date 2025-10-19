using Domain.Entities.Users;
using Domain.Primitives;

namespace Domain.Entities.Twitter;

public class Follow : Entity
{
    private Follow(string fromUserId, string followedUserId)
    {
        FromUserId = fromUserId;
        FollowedUserId = followedUserId;
    }

    public string FromUserId { get; private set; }
    public string FollowedUserId { get; private set; }
    public ApplicationUser FromUser { get; private set; }
    public ApplicationUser FollowedUser { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static Follow Create(Guid fromUserId, Guid followedUserId)
    {
        return new Follow(fromUserId.ToString(), followedUserId.ToString());
    }

    //followed user id, fk
    // => from and followed shouln't be the same
    //createdat
    //
}
