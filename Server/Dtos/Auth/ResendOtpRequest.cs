using System.ComponentModel.DataAnnotations;

namespace Server.Dtos.Auth;

public class ResendOtpRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;
}
