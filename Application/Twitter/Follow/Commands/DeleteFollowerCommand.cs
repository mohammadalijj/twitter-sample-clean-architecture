using Application.Abstractions.Messaging;

namespace Application.Twitter.Follow.Commands;

public sealed record DeleteFollowerCommand(Guid userId, Guid followerId) : ICommand<Guid>;

