using Application.Abstractions;
using Application.Abstractions.Messaging;
using Domain.Entities.Users;
using Domain.Errors;
using Domain.Repositories;
using Domain.Shared;

namespace Application.RefreshTokens.Commands;

internal sealed class UserGenerateRefreshTokenCommandHandler :
    ICommandHandler<UserGenerateRefreshTokenCommand, RefreshTokenResponse>
{
    private readonly IRefreshTokenRepository refreshTokenRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly IUserRepository userRepository;
    private readonly IJwtProvider jwtProvider;

    public UserGenerateRefreshTokenCommandHandler(IRefreshTokenRepository refreshTokenRepository,
        IUnitOfWork unitOfWork,
        IUserRepository userRepository,
        IJwtProvider jwtProvider)
    {
        this.refreshTokenRepository = refreshTokenRepository;
        this.unitOfWork = unitOfWork;
        this.userRepository = userRepository;
        this.jwtProvider = jwtProvider;
    }

    public async Task<Result<RefreshTokenResponse>> Handle(UserGenerateRefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var refreshToken = await refreshTokenRepository.GetByTokenAsync(request.refreshToken);

        if (refreshToken is null)
        {
            return Result.Failure<RefreshTokenResponse>(DomainErrors.User.RefreshTokenInvalid);

        }

        var user = await userRepository.GetByIdAsync(Guid.Parse(refreshToken.UserId));

        //jwt provider
        var jwttoken = await jwtProvider.Generate(user, refreshToken);

        //if new refresh token, store on db
        if (!jwttoken.RefreshToken.Equals(refreshToken.Token))
        {
            var newRefreshToken = RefreshToken.Create(
                Guid.NewGuid().ToString() + "-" + Guid.NewGuid().ToString(),
                jwttoken.Token,
                DateTime.UtcNow.AddMonths(6),
                user.Id);

            refreshTokenRepository.Add(newRefreshToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return jwttoken;
        }

        user.UpdateToken(jwttoken.Token);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return jwttoken;
    }
}
