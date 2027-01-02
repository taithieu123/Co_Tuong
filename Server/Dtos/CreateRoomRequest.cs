using System.ComponentModel.DataAnnotations;
using Server.Models;

namespace Server.Dtos;

public class CreateRoomRequest
{
    [StringLength(100)]
    public string? TenPhong { get; set; }

    [Required]
    public LoaiPhong LoaiPhong { get; set; }

    [StringLength(100, MinimumLength = 4)]
    public string? MatKhau { get; set; }

    [Range(60, 7200)]
    public int ThoiGianMoiBenGiay { get; set; }

    [Range(0, 60)]
    public short CongThemMoiNuocGiay { get; set; }

    public BenCo? BenCoMongMuon { get; set; }
}