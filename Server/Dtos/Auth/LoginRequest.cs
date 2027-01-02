using System.ComponentModel.DataAnnotations;

namespace Server.Dtos.Auth;

public class LoginRequest
{
    [Required]
    public string DinhDanh { get; set; } = null!; // email hoac ten_dang_nhap

    [Required]
    public string MatKhau { get; set; } = null!;

    public string? ThietBi { get; set; }
}
