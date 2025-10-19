using Application.Abstractions.Messaging;
using FluentValidation;

namespace Application.Twitter.Posts.Commands;

//todo : ask gpt
public sealed record CreatePostCommand(Guid userId, string text, string fileUrl) : ICommand<Guid>;

internal class CreatePostCommandValidator : AbstractValidator<CreatePostCommand>
{
    public CreatePostCommandValidator()
    {
        RuleFor(x => x.fileUrl).NotEmpty();

        RuleFor(x => x.text).NotEmpty().MaximumLength(250);
    }
}