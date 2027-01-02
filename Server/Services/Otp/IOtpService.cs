using Server.Models;

namespace Server.Services;

public enum OtpCheckResult { ThanhCong, KhongTonTai, HetHan, HetLuot, SaiMa }

public record OtpIssueResult(bool Ok, string? MaLoi, string? ThongBao, string? Ma, MaXacThuc? BanGhi)
{
    public static OtpIssueResult Success(string ma, MaXacThuc banGhi) => new(true, null, null, ma, banGhi);
    public static OtpIssueResult Fail(string maLoi, string thongBao) => new(false, maLoi, thongBao, null, null);
}

public interface IOtpService
{
    Task<OtpIssueResult> TaoMoiAsync(string email, long? nguoiDungId, LoaiMaXacThuc loai);
    Task<OtpCheckResult> KiemTraVaDanhDauAsync(string email, LoaiMaXacThuc loai, string ma);
}
