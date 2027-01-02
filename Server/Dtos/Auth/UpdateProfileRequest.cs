using System.ComponentModel.DataAnnotations;

namespace Server.Dtos.Auth;

public class UpdateProfileRequest
{
    [StringLength(100, MinimumLength = 1)]
    public string? TenHienThi { get; set; }

    [StringLength(500)]
    public string? AnhDaiDienUrl { get; set; }
}
