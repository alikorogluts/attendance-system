using WepApi.Entities;
using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.AspNetCore.Identity;
using System.Net.Mail;
using WepApi.Context;
using WepApi.Dto.AccountDtos;
using System.Security.Cryptography;

namespace WepApi.Services
{
    public class LoginServices
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;


        public LoginServices(
            ApplicationDbContext context
, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public int LoginCheck(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return 1;

            var student = _context.Students.FirstOrDefault(s => s.Email == email && s.Password == password);
            if (student != null)
                return 2;

            var teacher = _context.Teachers.FirstOrDefault(t => t.Email == email && t.Password == password);
            if (teacher != null)
                return 3;

            return 1;
        }

        public string RegisterUser(RegisterRequestDto data)
        {
            try
            {
                if (!IsEmailAvailable(data.email))
                {
                    return "Bu e-posta zaten kayıtlı";
                }

                if (data.email.EndsWith("@ogrenci.artvin.edu.tr"))
                {
                    // E-posta adresinde "@" öncesi öğrenci numarası olmalıdır.
                    var prefix = data.email.Split('@')[0];
                    if (!int.TryParse(prefix, out int studentNumber))
                    {
                        return "Geçersiz öğrenci numarası formatı";
                    }
                    var student = new Student
                    {
                        StudentId = studentNumber,
                        Email = data.email,
                        Password = data.password,
                        FullName = data.fullName
                    };

                    _context.Students.Add(student);
                }
                else if (data.email.EndsWith("@artvin.edu.tr"))
                {
                    var teacher = new Teacher
                    {
                        Email = data.email,
                        Password = data.password,
                        FullName = data.fullName
                    };
                    _context.Teachers.Add(teacher);
                }
                else
                {
                    return "Geçersiz e-posta formatı";
                }

                _context.SaveChanges();
                return "Kayıt başarıyla tamamlandı";
            }
            catch (Exception ex)
            {
                return $"Hata: {ex.Message}";
            }
        }

        public int SendCode(string email)
        {
            try
            {
                if (!IsEmailAvailable(email))
                {
                    return 0;
                }

                var code = new Random().Next(100000, 999999);
                var message = new MimeMessage();

                var senderEmail = _configuration["Email:SenderEmail"];
                var senderName = _configuration["Email:SenderName"];
                var smtpPassword = _configuration["Email:SmtpPassword"];
                var smtpServer = _configuration["Email:SmtpServer"];
                var smtpPort = int.Parse(_configuration["Email:SmtpPort"]);

                message.From.Add(new MailboxAddress(senderName, senderEmail));
                message.To.Add(new MailboxAddress("Kullanıcı", email));
                message.Subject = "Doğrulama Kodu";
                message.Body = new TextPart("plain")
                {
                    Text = $"Doğrulama kodunuz: {code}"
                };

                using var client = new MailKit.Net.Smtp.SmtpClient();
                client.Connect(smtpServer, smtpPort, false);
                client.Authenticate(senderEmail, smtpPassword);
                client.Send(message);
                client.Disconnect(true);

                return code;
            }
            catch
            {
                return 0;
            }
        }
        private bool IsEmailAvailable(string email)
        {
            return !_context.Students.Any(s => s.Email == email) && !_context.Teachers.Any(t => t.Email == email);
        }


        public string GetUserName(string email)
        {
            var student = _context.Students.FirstOrDefault(s => s.Email == email);
            if (student != null)
                return student.FullName;
            var teacher = _context.Teachers.FirstOrDefault(t => t.Email == email);
            return teacher?.FullName;
        }

        public int ForgetPassword(string email)
        {
            // Kullanıcı mevcut değilse çık
            if (IsEmailAvailable(email))
                return 0;

            var siteUrl = _context.ForgetPasswordSite.FirstOrDefault();
            if (siteUrl == null)
                return -2;

            try
            {
                // Karmaşık, güvenli ve uzun doğrulama kodu üretimi
                var code = GenerateUniqueSecureCode(); // Alfanumerik uzun ve güvenli kod

                var senderEmail = _configuration["Email:SenderEmail"];
                var senderName = _configuration["Email:SenderName"];
                var smtpServer = _configuration["Email:SmtpServer"];
                var smtpPort = int.Parse(_configuration["Email:SmtpPort"]);
                var smtpPassword = _configuration["Email:SmtpPassword"];

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(senderName, senderEmail));
                message.To.Add(new MailboxAddress("Kullanıcı", email));
                message.Subject = "Şifre Değiştirme";

                message.Body = new TextPart("plain")
                {
                    Text =
                        $@"Merhaba,

                        Aşağıdaki bağlantıya tıklayarak işleminizi tamamlayabilirsiniz:

                        {siteUrl.Url}{code}

                        🔒 Bu bağlantı güvenliğiniz için oluşturulmuştur ve yalnızca tek kullanımlıktır.  
                        ⏳ Bağlantının geçerlilik süresi: 5 dakika.

                        Eğer bu talebi siz oluşturmadıysanız, lütfen bu e-postayı dikkate almayınız.

                        İyi günler dileriz.  
                        Artvin Çoruh Üniversitesi"
                };


                using var client = new MailKit.Net.Smtp.SmtpClient();
                client.Connect(smtpServer, smtpPort, false);
                client.Authenticate(senderEmail, smtpPassword);
                client.Send(message);
                client.Disconnect(true);

                // Öğrenci ya da öğretmen için kodu veritabanında güncelle
                var student = _context.Students.FirstOrDefault(s => s.Email == email);
                if (student != null)
                {
                    student.ForgetPasswordCode = code;
                    student.ForgetPasswordCodeDate = DateTime.UtcNow.AddMinutes(5);
                }

                var teacher = _context.Teachers.FirstOrDefault(t => t.Email == email);
                if (teacher != null)
                {
                    teacher.ForgetPasswordCode = code;
                    teacher.ForgetPasswordCodeDate = DateTime.Now.AddMinutes(5);
                }
                _context.SaveChanges();

                return 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Mail gönderim hatası: {ex.Message}");
                return -1;
            }
        }

        public static string GenerateSecureCode(int length = 16)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";
            var code = new char[length];
            using var rng = RandomNumberGenerator.Create();
            byte[] data = new byte[length];

            rng.GetBytes(data);

            for (int i = 0; i < code.Length; i++)
            {
                var index = data[i] % chars.Length;
                code[i] = chars[index];
            }

            return new string(code); // Güvenli ve karışık bir kod döner
        }
        public string GenerateUniqueSecureCode(int length = 16)
        {
            string code;
            do
            {
                code = GenerateSecureCode(length);
            }
            while (
                _context.Students.Any(s => s.ForgetPasswordCode == code) ||
                _context.Teachers.Any(t => t.ForgetPasswordCode == code)
            );
            return code;
        }


    }
}
