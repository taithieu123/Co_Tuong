using System.ComponentModel.DataAnnotations;

namespace Server.Dtos.Auth;

public class ForgotPasswordRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;
}
