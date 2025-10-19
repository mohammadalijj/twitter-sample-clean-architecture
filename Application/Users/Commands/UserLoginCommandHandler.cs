using Application.Abstractions;
using Application.Abstractions.Messaging;
using Domain.Errors;
using Domain.Repositories;
using Domain.Shared;

namespace Application.Users.Commands;

internal sealed class UserLoginCommandHandler : ICommandHandler<UserLoginCommand, UserLoginResponse>
{
    private readonly IUserRepository userRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly IJwtProvider jwtProvider;

    public UserLoginCommandHandler(IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IJwtProvider jwtProvider)
    {
        this.userRepository = userRepository;
        this.unitOfWork = unitOfWork;
        this.jwtProvider = jwtProvider;
    }

    public async Task<Result<UserLoginResponse>> Handle(UserLoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByUsernameAsync(request.username,  cancellationToken);

        if (user is null)
        {
            return Result.Failure<UserLoginResponse>(DomainErrors.User.NotFound);
        }
        var checkPass = await userRepository.CheckPasswordAsync(user, request.password);

        if (!checkPass)
        {
            //change it to wrong password
            return Result.Failure<UserLoginResponse>(DomainErrors.User.WrongPassword);
        }


        RefreshTokens.Commands.RefreshTokenResponse generatedToken = await jwtProvider.Generate(user, null);

        //refresh token added in jwtProvider if needed.

        
        user.UpdateToken(generatedToken.Token);
        
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UserLoginResponse>.Success(new UserLoginResponse(generatedToken.Token,
            generatedToken.RefreshToken,
            generatedToken.ExpiresAt,
            user.EmailConfirmed,
            user.UserName,
            user.Email.Value));
    }
}
