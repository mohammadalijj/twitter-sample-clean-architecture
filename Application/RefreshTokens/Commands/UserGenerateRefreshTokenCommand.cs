using Application.Abstractions.Messaging;

namespace Application.RefreshTokens.Commands;

public sealed record UserGenerateRefreshTokenCommand(string token,
    string refreshToken) : ICommand<RefreshTokenResponse>;
