using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public sealed class RefreshTokenDto
{
    public string Token { get; set; }
    public string RefreshToken { get; set; }
}
