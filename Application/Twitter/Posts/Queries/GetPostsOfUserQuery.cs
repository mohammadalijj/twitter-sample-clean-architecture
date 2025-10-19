using Application.Abstractions.Messaging;
using Domain.Repositories.Twitter;
using Domain.Repositories;
using Domain.Shared;
using Domain.Errors;
using Mapster;

namespace Application.Twitter.Posts.Queries;
//return posts of user that followed
public sealed record GetPostsOfUserQuery(Guid userId) : IQuery<List<UserPostsResponse>>;

internal sealed class GetPostsOfUserQueryHandler : IQueryHandler<GetPostsOfUserQuery, List<UserPostsResponse>>
{
    private readonly IUserRepository userRepository;
    private readonly IPostRepository postRepository;
    private readonly IFollowRepository followRepository;

    public GetPostsOfUserQueryHandler(IUserRepository userRepository, IPostRepository postRepository, IFollowRepository followRepository)
    {
        this.userRepository = userRepository;
        this.postRepository = postRepository;
        this.followRepository = followRepository;
    }

    public async Task<Result<List<UserPostsResponse>>> Handle(GetPostsOfUserQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure<List<UserPostsResponse>>(DomainErrors.User.NotFound);
        }

        var followers = await followRepository.GetFollowersByUserId(request.userId);

        //mishe refactoresh kard inja ro
        var posts = await postRepository.GetByFollowedUserId(followers.Select(f => f.FollowedUserId).ToList());


        List<UserPostsResponse> postMapped = posts.Adapt<List<UserPostsResponse>>();

        return Result.Success(postMapped);

    }
}

//move it to right place
public class UserPostsResponse
{
    public string Text { get; set; }
    public string ImageUrl { get; set; }
    public int LikeCount { get; set; }
    //todo : complete it
}

