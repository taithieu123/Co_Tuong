using System.ComponentModel.DataAnnotations;
using Server.Models;

namespace Server.Dtos;

public class SaveBoardRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string TieuDe { get; set; } = null!;

    [StringLength(500)]
    public string? MoTa { get; set; }

    [Required]
    [StringLength(255)]
    public string MaFen { get; set; } = null!;

    [Required]
    public BenCo BenDangDi { get; set; }

    [Range(0, long.MaxValue)]
    public long? ThoiGianDoConLaiMs { get; set; }

    [Range(0, long.MaxValue)]
    public long? ThoiGianDenConLaiMs { get; set; }

    [Required]
    public string MaPhong { get; set; } = null!;

    [Required]
    public long TranCoId { get; set; }

    public bool LaCongKhai { get; set; } = false;
}