using System.ComponentModel.DataAnnotations;

namespace Server.Dtos.Auth;

public class RegisterRequest
{
    [Required]
    public string TenDangNhap { get; set; } = null!;

    [Required]
    public string MatKhau { get; set; } = null!;

    [Required]
    public string MatKhauXacNhan { get; set; } = null!;

    [Required]
    public string TenHienThi { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;
}
