using System.ComponentModel.DataAnnotations;

namespace Server.Dtos.Auth;

public class ChangePasswordRequest
{
    [Required]
    public string MatKhauCu { get; set; } = null!;

    [Required]
    public string MatKhauMoi { get; set; } = null!;

    [Required]
    public string MatKhauXacNhan { get; set; } = null!;
}
