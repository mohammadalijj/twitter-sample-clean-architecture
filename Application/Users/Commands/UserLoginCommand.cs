using Application.Abstractions.Messaging;

namespace Application.Users.Commands;

public sealed record UserLoginCommand
    (string username,
    string password) : ICommand<UserLoginResponse>;
