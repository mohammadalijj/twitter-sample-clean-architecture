namespace Application.Users.Queries.GetUserById;

public sealed record UserResponse(Guid userid, 
    string email,
    string username);
