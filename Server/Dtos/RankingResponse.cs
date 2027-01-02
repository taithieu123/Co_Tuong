namespace Server.Dtos;

public class RankingResponse
{
    public int Rank { get; set; }

    public long NguoiDungId { get; set; }

    public string TenDangNhap { get; set; } = null!;

    public string TenHienThi { get; set; } = null!;

    public string? AnhDaiDienUrl { get; set; }

    public int DiemXepHang { get; set; }

    public int TongSoTran { get; set; }

    public int SoTranThang { get; set; }

    public int SoTranHoa { get; set; }

    public int SoTranThua { get; set; }

    public double TyLeThang { get; set; }
}