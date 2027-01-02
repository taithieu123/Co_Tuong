using System.ComponentModel.DataAnnotations;

namespace Server.Dtos.Auth;

public class RefreshRequest
{
    [Required]
    public string RefreshToken { get; set; } = null!;
}
