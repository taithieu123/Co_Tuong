namespace Server.Services;

public interface IEmailService
{
    Task GuiMaXacThucAsync(string email, string ma, string loai, string tenHienThi);
}
