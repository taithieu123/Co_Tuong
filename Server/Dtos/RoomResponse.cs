using Server.Models;

namespace Server.Dtos;

public class RoomResponse
{
    public long Id { get; set; }

    public string MaPhong { get; set; } = null!;

    public string? TenPhong { get; set; }

    public long NguoiTaoId { get; set; }

    public string TenNguoiTao { get; set; } = null!;

    public LoaiPhong LoaiPhong { get; set; }

    public TrangThaiPhong TrangThai { get; set; }

    public int ThoiGianMoiBenGiay { get; set; }

    public short CongThemMoiNuocGiay { get; set; }

    public DateTime TaoLuc { get; set; }

    public DateTime? HetHanLuc { get; set; }

    public List<RoomMemberResponse> ThanhVien { get; set; } = new();
}

public class RoomMemberResponse
{
    public long NguoiDungId { get; set; }

    public string TenHienThi { get; set; } = null!;

    public string? AnhDaiDienUrl { get; set; }

    public VaiTroThanhVien VaiTro { get; set; }

    public BenCo? BenCoMongMuon { get; set; }

    public bool SanSang { get; set; }
}