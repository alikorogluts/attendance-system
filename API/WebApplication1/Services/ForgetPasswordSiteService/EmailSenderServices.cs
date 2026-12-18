using Microsoft.EntityFrameworkCore;
using MimeKit;
using WepApi.Context;

namespace WepApi.Services.ForgetPasswordSiteService
{
    public class EmailSenderServices
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;


        public EmailSenderServices(
            ApplicationDbContext context
, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        public int SendPasswordChangedEmail(string email, string fullName)
        {
            var siteInfo = _context.ForgetPasswordSite.FirstOrDefault();
            if (siteInfo == null)
                return -2;

            try
            {
                var senderEmail = _configuration["Email:SenderEmail"];
                var senderName = _configuration["Email:SenderName"];
                var smtpServer = _configuration["Email:SmtpServer"];
                var smtpPort = int.Parse(_configuration["Email:SmtpPort"]);
                var smtpPassword = _configuration["Email:SmtpPassword"];

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(senderName, senderEmail));
                message.To.Add(new MailboxAddress(fullName, email));
                message.Subject = "Şifre Başarıyla Güncellendi";

                message.Body = new TextPart("plain")
                {
                    Text =
                            $@"Sayın {fullName},

                    📌 Şifreniz başarılı bir şekilde güncellenmiştir.

                    Eğer bu işlemi siz gerçekleştirmediyseniz, lütfen en kısa sürede bizimle iletişime geçin ya da sistem yöneticinize başvurun.

                    Herhangi bir sorun olması durumunda destek ekibimizle iletişime geçebilirsiniz.

                    İyi günler dileriz.  
                    Artvin Çoruh Üniversitesi"
                };

                using var client = new MailKit.Net.Smtp.SmtpClient();
                client.Connect(smtpServer, smtpPort, false);
                client.Authenticate(senderEmail, smtpPassword);
                client.Send(message);
                client.Disconnect(true);

                return 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Mail gönderim hatası: {ex.Message}");
                return -1;
            }
        }

    }
}
