using Application.DTOs.Twitter;
using Application.Twitter.Follow.Commands;
using Application.Twitter.Follow.Queries;
using Application.Twitter.Posts.Commands;
using Application.Twitter.Posts.Queries;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Abstractions;
using System.Security.Claims;

namespace Presentation.Controllers.Twitter;

[Authorize]
[Route("api/follow")]
public sealed class FollowController : ApiController
{
    public FollowController(ISender sender)
        : base(sender)
    {
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        //check for null

        var query = new GetFollowersOfUserQuery(Guid.Parse(userId));

        Result response = await Sender.Send(query, cancellationToken);

        return response.IsSuccess ? Ok() : NotFound(response.Error);
        //get all follower of user
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateFollowerDto createFollowerDto, CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        //check for null

        var command = new CreateNewFollowerCommand(Guid.Parse(userId), createFollowerDto.destId);

        Result response = await Sender.Send(command, cancellationToken);

        return response.IsSuccess ? Ok() : NotFound(response.Error);
    }


    //todo : if time remain
    //[HttpDelete]
    //public async Task<IActionResult> Delete(CancellationToken cancellationToken = default)
    //{
    //    //delete follower of user
    //}
}
[Authorize]
[Route("api/posts")]
public sealed class PostsController : ApiController
{
    public PostsController(ISender sender)
    : base(sender)
    {
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        //check for null

        var query = new GetPostsOfUserQuery(Guid.Parse(userId));

        Result response = await Sender.Send(query, cancellationToken);

        return response.IsSuccess ? Ok() : NotFound(response.Error);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreatePostDto createPostDto, CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        //check for null

        var command = new CreatePostCommand(Guid.Parse(userId), createPostDto.text,createPostDto.imageUrl);

        Result response = await Sender.Send(command, cancellationToken);

        return response.IsSuccess ? Ok() : NotFound(response.Error);

    }
}