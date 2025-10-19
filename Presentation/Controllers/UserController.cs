using Application.DTOs;
using Application.DTOs.UserDtos;
using Application.RefreshTokens.Commands;
using Application.Users.Commands;
using Application.Users.Queries.GetUserById;
using Domain.Shared;
using Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Abstractions;
using System.Threading;

namespace Presentation.Controllers;

[Route("api/user")]
public sealed class UserController : ApiController
{
    public UserController(ISender sender) : base(sender)
    {
    }
    //todo 
    
    //get
    [HttpGet]
    [Authorize] //todo : maybe it's want a role
    public async Task<IActionResult> Get()
    {
        Guid id;
        var query = new GetUserByIdQuery(Guid.Parse(User.Identity.Name));

        Result<UserResponse> response = await Sender.Send(query);

        return response.IsSuccess ? Ok(response.Value) : NotFound(response.Error);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginDto value, CancellationToken cancellationToken = default)
    {
        var command = new UserLoginCommand(value.username,
            value.password);

        Result<UserLoginResponse> response = await Sender.Send(command, cancellationToken);

        return response.IsSuccess ? Ok(response.Value) : NotFound(response.Error);
    }


    //register
    [HttpPost("register")]
    public async Task<IActionResult> Post([FromBody] CreateUserDto value, CancellationToken cancellationToken = default)
    {

        var command = new CreateUserCommand(value.Email,
            value.Username,
            value.Password);

        Result<Guid> response = await Sender.Send(command, cancellationToken);

        return response.IsSuccess ? Ok(response.Value) : NotFound(response.Error);
    }



    //[Authorize]
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto refreshTokenDto, CancellationToken cancellationToken = default)
    {
        var command = new UserGenerateRefreshTokenCommand(refreshTokenDto.Token, 
            refreshTokenDto.RefreshToken);

        Result<RefreshTokenResponse> response = await Sender.Send(command, cancellationToken);

        return response.IsSuccess ? Ok(response.Value) : NotFound(response.Error);
    }

}
