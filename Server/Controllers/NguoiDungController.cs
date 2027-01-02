using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.Dtos.Auth;
using Server.Dtos.Common;
using Server.Services;

namespace Server.Controllers;

[ApiController]
[Route("api/nguoi-dung")]
[Authorize]
public class NguoiDungController(IAuthService authService) : ControllerBase
{
    private long UserId => long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("toi")]
    public async Task<IActionResult> GetToi()
    {
        var kq = await authService.GetProfileAsync(UserId);
        return KetQua(kq);
    }

    [HttpPatch("toi")]
    public async Task<IActionResult> UpdateToi(UpdateProfileRequest req)
    {
        var kq = await authService.UpdateProfileAsync(UserId, req);
        return KetQua(kq);
    }

    [HttpPatch("toi/mat-khau")]
    public async Task<IActionResult> DoiMatKhau(ChangePasswordRequest req)
    {
        var kq = await authService.ChangePasswordAsync(UserId, null, req);
        return KetQua(kq);
    }

    [HttpGet("toi/lich-su-diem")]
    public async Task<IActionResult> LichSuDiem([FromQuery] int limit = 20, [FromQuery] int offset = 0)
    {
        var kq = await authService.GetLichSuDiemAsync(UserId, limit, offset);
        return KetQua(kq);
    }

    private IActionResult KetQua(ServiceResult kq) => kq.Ok
        ? Ok(new { ok = true })
        : StatusCode(kq.StatusCode, new ErrorResponse(kq.MaLoi!, kq.ThongBao!));

    private IActionResult KetQua<T>(ServiceResult<T> kq) => kq.Ok
        ? Ok(kq.Data)
        : StatusCode(kq.StatusCode, new ErrorResponse(kq.MaLoi!, kq.ThongBao!));
}
