using System.ComponentModel.DataAnnotations;

namespace Server.Dtos.Auth;

public class LogoutRequest
{
    [Required]
    public string RefreshToken { get; set; } = null!;
}
