using Domain.Primitives;

namespace Domain.DomainEvents;

public sealed record UserCommentRepliedDomainEvent(Guid UserId, Guid CommentId) : IDomainEvent;
