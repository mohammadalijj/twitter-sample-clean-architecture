using Application.Abstractions.Messaging;
using Domain.Repositories.Twitter;
using Domain.Repositories;
using Domain.Shared;
using Domain.Errors;
using Domain.Entities.Twitter;

namespace Application.Twitter.Posts.Commands;

internal sealed class CreatePostCommandHandler : ICommandHandler<CreatePostCommand, Guid>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IUserRepository userRepository;
    private readonly IPostRepository postRepository;

    public CreatePostCommandHandler(IUnitOfWork unitOfWork, IUserRepository userRepository, IPostRepository postRepository)
    {
        this.unitOfWork = unitOfWork;
        this.userRepository = userRepository;
        this.postRepository = postRepository;
    }

    public async Task<Result<Guid>> Handle(CreatePostCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure<Guid>(DomainErrors.User.NotFound);
        }

        Post newPost = Post.Create(request.userId, request.text, request.fileUrl);

        postRepository.Add(newPost);


        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(newPost.Id);
    }
}