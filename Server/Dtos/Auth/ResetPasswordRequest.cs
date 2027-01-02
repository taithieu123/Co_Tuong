using System.ComponentModel.DataAnnotations;

namespace Server.Dtos.Auth;

public class ResetPasswordRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [StringLength(6, MinimumLength = 6)]
    public string MaXacThuc { get; set; } = null!;

    [Required]
    public string MatKhauMoi { get; set; } = null!;

    [Required]
    public string MatKhauXacNhan { get; set; } = null!;
}
