using Domain.Primitives;

namespace Domain.Entities.Users;

public class RefreshToken : Entity
{

    public RefreshToken(string token, string jwtId, DateTime dateExpire, string userId)
    {
        Token = token;
        JwtId = jwtId;
        DateAdded = DateTime.UtcNow;
        DateExpire = dateExpire;
        IsRevoked = false;
        UserId = userId;
    }

    public string Token { get; private set; }
    public string JwtId { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTime DateAdded { get; private set; }
    public DateTime DateExpire { get; private set; }

    public string UserId { get; private set; }
    public ApplicationUser User { get; private set; }


    public void UpdateJwtId(string jwtId)
    {
        JwtId = jwtId;
    }
    public static RefreshToken Create(string token, string jwtId, DateTime dateExpire, string userId)
    {
        return new RefreshToken(token,
            jwtId,
            dateExpire,
            userId);
    }

    public void Revoke()
    {
        IsRevoked = true;
    }

    //i'm not sure, that i need this
    //public bool IsValid() => !IsRevoked && DateExpire > DateTime.UtcNow;
}
