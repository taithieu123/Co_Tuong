using Microsoft.EntityFrameworkCore;
using Server.Models;

namespace Server.Services;

public class OtpCleanupService(IServiceScopeFactory scopeFactory, ILogger<OtpCleanupService> logger)
    : BackgroundService
{
    private static readonly TimeSpan ChuKy = TimeSpan.FromHours(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(ChuKy, stoppingToken);
                await DonDepAsync(stoppingToken);
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                logger.LogError(ex, "Loi khi don dep tai khoan chua xac thuc");
            }
        }
    }

    private async Task DonDepAsync(CancellationToken ct)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hanXoa = DateTime.UtcNow.AddHours(-24);
        var soLuong = await db.NguoiDung
            .Where(u => u.TrangThai == TrangThaiNguoiDung.CHUA_KICH_HOAT && u.TaoLuc < hanXoa)
            .ExecuteDeleteAsync(ct);
        if (soLuong > 0)
            logger.LogInformation("Da xoa {SoLuong} tai khoan chua xac thuc qua 24h", soLuong);
    }
}
