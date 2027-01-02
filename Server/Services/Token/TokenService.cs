using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Server.Models;

namespace Server.Services;

public class TokenService(AppDbContext db, IConfiguration config) : ITokenService
{
    public async Task<TokenResult> TaoTokenAsync(NguoiDung nguoiDung, string? thietBi)
    {
        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))
            .Replace('+', '-').Replace('/', '_').TrimEnd('=');

        var phien = new PhienDangNhap
        {
            NguoiDungId = nguoiDung.Id,
            RefreshTokenHash = HashRefreshToken(refreshToken),
            ThietBi = thietBi,
            HetHanLuc = DateTime.UtcNow.AddDays(int.Parse(config["Jwt:RefreshTokenDays"] ?? "30")),
            TaoLuc = DateTime.UtcNow
        };
        db.PhienDangNhap.Add(phien);
        await db.SaveChangesAsync(); // can Id phien cho claim sid

        var accessToken = TaoAccessToken(nguoiDung, phien);
        return new TokenResult(accessToken, refreshToken, phien.Id);
    }

    public async Task SaveTokenAsync() => await db.SaveChangesAsync();

    public string TaoAccessToken(NguoiDung nguoiDung, PhienDangNhap phien)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]
            ?? throw new InvalidOperationException("Thieu Jwt:Key trong user-secrets")));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, nguoiDung.Id.ToString()),
            new Claim(ClaimTypes.Name, nguoiDung.TenDangNhap),
            new Claim("sid", phien.Id.ToString()),
            new Claim("ten_hien_thi", nguoiDung.TenHienThi)
        };

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"] ?? "CoTuong",
            audience: config["Jwt:Audience"] ?? "CoTuongClient",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(config["Jwt:AccessTokenMinutes"] ?? "15")),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<TokenResult?> LamMoiAsync(string refreshToken)
    {
        var hash = HashRefreshToken(refreshToken);
        var bayGio = DateTime.UtcNow;
        var phien = await db.PhienDangNhap
            .Include(p => p.NguoiDung)
            .FirstOrDefaultAsync(p => p.RefreshTokenHash == hash);

        if (phien == null || phien.ThuHoiLuc != null || phien.HetHanLuc <= bayGio)
            return null;
        if (phien.NguoiDung == null || phien.NguoiDung.TrangThai != TrangThaiNguoiDung.ACTIVE)
            return null;

        // xoay vong: cap nhat hash + han moi cho cung phien
        var refreshMoi = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))
            .Replace('+', '-').Replace('/', '_').TrimEnd('=');
        phien.RefreshTokenHash = HashRefreshToken(refreshMoi);
        phien.HetHanLuc = bayGio.AddDays(int.Parse(config["Jwt:RefreshTokenDays"] ?? "30"));

        var accessToken = TaoAccessToken(phien.NguoiDung, phien);
        await db.SaveChangesAsync();
        return new TokenResult(accessToken, refreshMoi, phien.Id);
    }

    public string HashRefreshToken(string refreshToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken))).ToLowerInvariant();

    public long? LayPhienIdTuClaims(ClaimsPrincipal user)
    {
        var sid = user.FindFirst("sid")?.Value;
        return long.TryParse(sid, out var id) ? id : null;
    }
}
