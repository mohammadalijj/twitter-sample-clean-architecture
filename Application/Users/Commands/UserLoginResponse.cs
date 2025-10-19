namespace Application.Users.Commands;

//todo : complete this
public sealed record UserLoginResponse(string token,
    string refreshToken,
    DateTime expiresAt,
    bool isEmailVerified,
    string username,
    string email);
