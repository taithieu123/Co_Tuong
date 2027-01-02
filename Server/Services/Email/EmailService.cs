using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace Server.Services;

public class EmailService(IConfiguration config, ILogger<EmailService> logger) : IEmailService
{
    public async Task GuiMaXacThucAsync(string email, string ma, string loai, string tenHienThi)
    {
        var tieuDe = loai == "DANG_KY" ? "Ma xac thuc dang ky - Ky Dai" : "Ma dat lai mat khau - Ky Dai";
        var noiDung = $"""
            Xin chao {tenHienThi},

            Ma xac thuc cua ban la: {ma}
            Ma co hieu luc trong 5 phut.

            Neu ban khong yeu cau ma nay, vui long bo qua email.
            """;

        var host = config["Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host))
        {
            logger.LogWarning("[DEV] Chua cau hinh Smtp -> OTP cho {Email}: {Ma} ({TieuDe})", email, ma, tieuDe);
            return;
        }

        var port = int.Parse(config["Smtp:Port"] ?? "587");
        var user = config["Smtp:User"]!;
        var pass = config["Smtp:Pass"]!;
        var from = config["Smtp:From"] ?? user;

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Ky Dai", from));
        message.To.Add(new MailboxAddress(tenHienThi, email));
        message.Subject = tieuDe;
        message.Body = new TextPart("plain") { Text = noiDung };

        using var client = new SmtpClient();
        await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(user, pass);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
