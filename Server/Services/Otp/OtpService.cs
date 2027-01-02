using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Server.Models;

namespace Server.Services;

public class OtpService(AppDbContext db) : IOtpService
{
    private static readonly TimeSpan HieuLuc = TimeSpan.FromMinutes(5);
    private const int MaxSoLanSai = 5;
    private static readonly TimeSpan CooldownGuiLai = TimeSpan.FromSeconds(60);

    public async Task<OtpIssueResult> TaoMoiAsync(string email, long? nguoiDungId, LoaiMaXacThuc loai)
    {
        var emailChuanHoa = email.Trim().ToLowerInvariant();
        var moiNhat = await db.MaXacThuc
            .Where(x => x.Email == emailChuanHoa && x.Loai == loai && x.DaSuDungLuc == null)
            .OrderByDescending(x => x.TaoLuc)
            .FirstOrDefaultAsync();

        var bayGio = DateTime.UtcNow;
        if (moiNhat?.LanGuiCuoiLuc != null && bayGio - moiNhat.LanGuiCuoiLuc < CooldownGuiLai)
        {
            var conLai = (int)Math.Ceiling((CooldownGuiLai - (bayGio - moiNhat.LanGuiCuoiLuc.Value)).TotalSeconds);
            return OtpIssueResult.Fail("OTP_QUA_LAN_GUI", $"Vui long doi {conLai} giay truoc khi yeu cau ma moi.");
        }

        var ma = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        var banGhi = new MaXacThuc
        {
            NguoiDungId = nguoiDungId,
            Email = emailChuanHoa,
            MaXacThucHash = Hash(ma),
            Loai = loai,
            HetHanLuc = bayGio + HieuLuc,
            SoLanSai = 0,
            LanGuiCuoiLuc = bayGio,
            TaoLuc = bayGio
        };
        db.MaXacThuc.Add(banGhi);
        await db.SaveChangesAsync();
        return OtpIssueResult.Success(ma, banGhi);
    }

    public async Task<OtpCheckResult> KiemTraVaDanhDauAsync(string email, LoaiMaXacThuc loai, string ma)
    {
        var emailChuanHoa = email.Trim().ToLowerInvariant();
        var banGhi = await db.MaXacThuc
            .Where(x => x.Email == emailChuanHoa && x.Loai == loai && x.DaSuDungLuc == null)
            .OrderByDescending(x => x.TaoLuc)
            .FirstOrDefaultAsync();

        if (banGhi == null) return OtpCheckResult.KhongTonTai;
        if (banGhi.HetHanLuc <= DateTime.UtcNow) return OtpCheckResult.HetHan;
        if (banGhi.SoLanSai >= MaxSoLanSai) return OtpCheckResult.HetLuot;
        if (banGhi.MaXacThucHash != Hash(ma))
        {
            banGhi.SoLanSai++;
            await db.SaveChangesAsync();
            return banGhi.SoLanSai >= MaxSoLanSai ? OtpCheckResult.HetLuot : OtpCheckResult.SaiMa;
        }

        banGhi.DaSuDungLuc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return OtpCheckResult.ThanhCong;
    }

    public static string Hash(string ma) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(ma.Trim()))).ToLowerInvariant();
}
