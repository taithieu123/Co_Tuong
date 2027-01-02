using Server.Dtos.Auth;
using Server.Dtos.Common;

namespace Server.Services;

public interface IAuthService
{
    Task<ServiceResult> RegisterAsync(RegisterRequest req);
    Task<ServiceResult<AuthResponse>> VerifyOtpAsync(VerifyOtpRequest req);
    Task<ServiceResult> ResendOtpAsync(ResendOtpRequest req);
    Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest req);
    Task<ServiceResult<AuthResponse>> RefreshAsync(RefreshRequest req);
    Task<ServiceResult> LogoutAsync(LogoutRequest req);
    Task<ServiceResult> LogoutAllAsync(long nguoiDungId);
    Task<ServiceResult<List<PhienDangNhapDto>>> GetSessionsAsync(long nguoiDungId);
    Task<ServiceResult> RevokeSessionAsync(long nguoiDungId, long phienId);
    Task<ServiceResult> ForgotPasswordAsync(ForgotPasswordRequest req);
    Task<ServiceResult> ResetPasswordAsync(ResetPasswordRequest req);
    Task<ServiceResult> ChangePasswordAsync(long nguoiDungId, long? phienId, ChangePasswordRequest req);
    Task<ServiceResult<NguoiDungDto>> GetProfileAsync(long nguoiDungId);
    Task<ServiceResult<NguoiDungDto>> UpdateProfileAsync(long nguoiDungId, UpdateProfileRequest req);
    Task<ServiceResult<List<LichSuDiemDto>>> GetLichSuDiemAsync(long nguoiDungId, int limit, int offset);
}
