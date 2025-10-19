using Application.Abstractions.Messaging;
using Domain.Errors;
using Domain.Repositories;
using Domain.Shared;

namespace Application.Users.Queries.GetUserById;

internal class GetUserByIdQueryHandler :
    IQueryHandler<GetUserByIdQuery, UserResponse>
{
    private readonly IUserRepository userRepository;

    public GetUserByIdQueryHandler(IUserRepository userRepository)
    {
        this.userRepository = userRepository;
    }

    public async Task<Result<UserResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.userId, cancellationToken);

        if(user is null)
        {
            return Result.Failure<UserResponse>(DomainErrors.User.NotFound);
        }

        var response = new UserResponse(request.userId, user.Email.Value, user.UserName);

        return response;
    }
}
