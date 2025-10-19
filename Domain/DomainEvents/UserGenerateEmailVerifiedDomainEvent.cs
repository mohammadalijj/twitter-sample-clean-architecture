using Domain.Primitives;

namespace Domain.DomainEvents;

public sealed record UserGenerateEmailVerifiedDomainEvent(Guid UserId): IDomainEvent;
