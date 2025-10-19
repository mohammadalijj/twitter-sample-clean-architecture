using Application.Abstractions.Messaging;
using Application.Twitter.Posts.Queries;
using Domain.Errors;
using Domain.Repositories;
using Domain.Repositories.Twitter;
using Domain.Shared;
using Mapster;

namespace Application.Twitter.Follow.Queries;

public sealed record GetFollowersOfUserQuery(Guid userId) : IQuery<List<UserFollowersResponse>>;


internal sealed class GetFollowersOfUserQueryHandler : IQueryHandler<GetFollowersOfUserQuery, List<UserFollowersResponse>>
{

    private readonly IUserRepository userRepository;
    private readonly IFollowRepository followRepository;

    public async Task<Result<List<UserFollowersResponse>>> Handle(GetFollowersOfUserQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure<List<UserFollowersResponse>>(DomainErrors.User.NotFound);
        }

        var followers = await followRepository.GetFollowersByUserId(request.userId);


        //todo : ehtemalan inja config bekhaym
        List<UserFollowersResponse> mapped = followers.Adapt<List<UserFollowersResponse>>();

        return Result.Success(mapped);
    }
}



public class UserFollowersResponse
{
    public string FollowerId { get; set; }
    public string Username { get; set; }
}