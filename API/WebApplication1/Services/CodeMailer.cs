using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace WepApi.Services;

public interface ICodeMailer
{
    Task Send(string email, string code, CancellationToken token);
}

public sealed class CodeMailer(IConfiguration config) : ICodeMailer
{
    public async Task Send(string email, string code, CancellationToken token)
    {
        var user = config["SMTP_USER"];
        var password = config["SMTP_APP_PASSWORD"];
        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("SMTP settings missing");
        var mail = new MimeMessage();
        mail.From.Add(new MailboxAddress("Attendance", user));
        mail.To.Add(new MailboxAddress("", email));
        mail.Subject = "Yoklama hesap doğrulama";
        mail.Body = new TextPart("plain") { Text = $"Doğrulama kodunuz {code}. Kod 5 dakika geçerlidir." };
        using var client = new SmtpClient();
        await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls, token);
        await client.AuthenticateAsync(user, password, token);
        await client.SendAsync(mail, token);
        await client.DisconnectAsync(true, token);
    }
}
