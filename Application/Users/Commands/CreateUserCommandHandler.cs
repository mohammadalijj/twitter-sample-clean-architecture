using Application.Abstractions.Messaging;
using Domain.Entities.Users;
using Domain.Errors;
using Domain.Repositories;
using Domain.Shared;
using Domain.ValueObjects;

namespace Application.Users.Commands;

internal sealed class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, Guid>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserCommandHandler(IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        this._userRepository = userRepository;
        this._unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        Result<Email> emailResult = Email.Create(request.email);
        //chk email
        if (emailResult.IsFailure)
        {
            return Result.Failure<Guid>(DomainErrors.Email.InvalidFormat);
        }
        //chk username
        if (!await _userRepository.IsUsernameUniqueAsync(request.username, cancellationToken))
        {
            return Result.Failure<Guid>(Domain.Errors.DomainErrors.Username.UsernameUsedBefore);
        }
        if (!await _userRepository.IsEmailUniqueAsync(emailResult.Value, cancellationToken))
        {
            return Result.Failure<Guid>(Domain.Errors.DomainErrors.Email.UsedBefore);
        }

        //chk strength and length of password

        var user = ApplicationUser.Create(emailResult.Value, request.username, request.password);

        Microsoft.AspNetCore.Identity.IdentityResult createdRes = await _userRepository.Add(user, request.password);
        if (!createdRes.Succeeded)
        {
            return Result.Failure<Guid>(Domain.Errors.DomainErrors.Password.InvalidFormat);

        }
        //await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new Guid(user.Id));
    }
}
