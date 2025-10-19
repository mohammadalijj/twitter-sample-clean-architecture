using Domain.Errors;
using Domain.Primitives;
using Domain.Shared;

namespace Domain.ValueObjects;

public sealed class Title : ValueObject
{
    //todo : chand bashe ?
    public const int MaxLength = 15500;

    private Title(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Result<Title> Create(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return Result.Failure<Title>(DomainErrors.Title.Empty);
        }

        if (title.Length > MaxLength)
        {
            return Result.Failure<Title>(DomainErrors.Title.TooLong);
        }

        return new Title(title);
    }

    public override IEnumerable<object> GetAtomicValues()
    {
        yield return Value;
    }
}