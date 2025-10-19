using Domain.Entities.Users;
using Domain.Primitives;

namespace Domain.Entities.Twitter;

public class Post : Entity
{
    private Post(string userId, string text, string imageUrl)
    {
        UserId = userId;
        Text = text;
        ImageUrl = imageUrl;
    }

    public string UserId { get; private set; }
    public ApplicationUser User { get; private set; }
    public string Text { get; private set; }
    public string ImageUrl { get; private set; }
    public int LikeCount { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static Post Create(Guid userId, string text, string imageUrl)
    {
        return new Post(userId.ToString(), text, imageUrl);
    }
}
