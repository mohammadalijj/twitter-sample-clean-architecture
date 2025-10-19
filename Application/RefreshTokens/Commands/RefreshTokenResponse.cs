namespace Application.RefreshTokens.Commands;

public sealed class RefreshTokenResponse
{
    public string Token { get; set; }
    public string RefreshToken { get; set; }
    public DateTime ExpiresAt { get; set; }
}
