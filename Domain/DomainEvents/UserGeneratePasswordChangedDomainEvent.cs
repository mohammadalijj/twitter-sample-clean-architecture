using Domain.Primitives;

namespace Domain.DomainEvents;

public sealed record UserGeneratePasswordChangedDomainEvent(Guid UserId) : IDomainEvent;
