using Application.Abstractions.Messaging;

namespace Application.Users.Commands;

public sealed record CreateUserCommand
    (string email,
    string username,
    string password): ICommand<Guid>;
