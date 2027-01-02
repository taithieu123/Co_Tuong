using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.Dtos.Auth;
using Server.Dtos.Common;
using Server.Services;

namespace Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService, ITokenService tokenService) : ControllerBase
{
    private long? UserId => long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        var kq = await authService.RegisterAsync(req);
        return KetQua(kq);
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp(VerifyOtpRequest req)
    {
        var kq = await authService.VerifyOtpAsync(req);
        return KetQua(kq);
    }

    [HttpPost("resend-otp")]
    public async Task<IActionResult> ResendOtp(ResendOtpRequest req)
    {
        var kq = await authService.ResendOtpAsync(req);
        return KetQua(kq);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var kq = await authService.LoginAsync(req);
        return KetQua(kq);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshRequest req)
    {
        var kq = await authService.RefreshAsync(req);
        return KetQua(kq);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutRequest req)
    {
        var kq = await authService.LogoutAsync(req);
        return KetQua(kq);
    }

    [HttpPost("logout-all")]
    [Authorize]
    public async Task<IActionResult> LogoutAll()
    {
        var kq = await authService.LogoutAllAsync(UserId!.Value);
        return KetQua(kq);
    }

    [HttpGet("sessions")]
    [Authorize]
    public async Task<IActionResult> Sessions()
    {
        var kq = await authService.GetSessionsAsync(UserId!.Value);
        return KetQua(kq);
    }

    [HttpDelete("sessions/{id:long}")]
    [Authorize]
    public async Task<IActionResult> RevokeSession(long id)
    {
        var kq = await authService.RevokeSessionAsync(UserId!.Value, id);
        return KetQua(kq);
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest req)
    {
        var kq = await authService.ForgotPasswordAsync(req);
        return KetQua(kq);
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest req)
    {
        var kq = await authService.ResetPasswordAsync(req);
        return KetQua(kq);
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest req)
    {
        var kq = await authService.ChangePasswordAsync(UserId!.Value, tokenService.LayPhienIdTuClaims(User), req);
        return KetQua(kq);
    }

    private IActionResult KetQua(ServiceResult kq) => kq.Ok
        ? Ok(new { ok = true })
        : StatusCode(kq.StatusCode, new ErrorResponse(kq.MaLoi!, kq.ThongBao!));

    private IActionResult KetQua<T>(ServiceResult<T> kq) => kq.Ok
        ? Ok(kq.Data)
        : StatusCode(kq.StatusCode, new ErrorResponse(kq.MaLoi!, kq.ThongBao!));
}
