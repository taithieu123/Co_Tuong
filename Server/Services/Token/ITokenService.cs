using Server.Models;

namespace Server.Services;

public record TokenResult(string AccessToken, string RefreshToken, long PhienId);

public interface ITokenService
{
    Task<TokenResult> TaoTokenAsync(NguoiDung nguoiDung, string? thietBi);
    Task<TokenResult?> LamMoiAsync(string refreshToken);
    string HashRefreshToken(string refreshToken);
    long? LayPhienIdTuClaims(System.Security.Claims.ClaimsPrincipal user);
}
