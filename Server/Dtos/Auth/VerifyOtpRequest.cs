using System.ComponentModel.DataAnnotations;

namespace Server.Dtos.Auth;

public class VerifyOtpRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [StringLength(6, MinimumLength = 6)]
    public string MaOtp { get; set; } = null!;

    public string? ThietBi { get; set; }
}
