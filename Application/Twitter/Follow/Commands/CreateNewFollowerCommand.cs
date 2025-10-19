using Application.Abstractions.Messaging;
using Domain.Errors;
using Domain.Repositories;
using Domain.Repositories.Twitter;
using Domain.Shared;

namespace Application.Twitter.Follow.Commands;

public sealed record CreateNewFollowerCommand(Guid userId, Guid followerId) : ICommand<Guid>;

internal sealed class CreateNewFollowerCommandHandler : ICommandHandler<CreateNewFollowerCommand, Guid>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IUserRepository userRepository;
    private readonly IFollowRepository followRepository;

    public CreateNewFollowerCommandHandler(IUnitOfWork unitOfWork, IUserRepository userRepository)
    {
        this.unitOfWork = unitOfWork;
        this.userRepository = userRepository;
    }

    public async Task<Result<Guid>> Handle(CreateNewFollowerCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.userId, cancellationToken);
        var followeduser = await userRepository.GetByIdAsync(request.followerId, cancellationToken);
        if (user is null || followeduser is null)
        {
            return Result.Failure<Guid>(DomainErrors.User.NotFound);
        }

        //check for existensi
        var followerExist = await followRepository.IsFollowerExist(request.userId, request.followerId);
        if (followerExist)
        {
            //send error
        }

        Domain.Entities.Twitter.Follow newFollower = Domain.Entities.Twitter.Follow.Create(request.userId, request.followerId);

        followRepository.Add(newFollower);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(newFollower.Id);

    }
}