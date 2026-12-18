using AttendanceSystem.UI.Context;
using AttendanceSystem.UI.Models;
using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using MailKit.Security;

namespace AttendanceSystem.UI.Services
{
    public class LoginServices
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoginServices(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public int LoginCheck(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return 1;

            var student = _context.Students.FirstOrDefault(s => s.Email == email);
            if (student != null && Verify(email, student.Password, password))
                return 2;

            var teacher = _context.Teachers.FirstOrDefault(t => t.Email == email);
            if (teacher != null && Verify(email, teacher.Password, password))
                return 3;

            return 1;
        }

        private static readonly PasswordHasher<string> Hasher = new();
        private static bool Verify(string email, string hash, string password)
        {
            if (string.IsNullOrWhiteSpace(hash)) return false;
            try { return Hasher.VerifyHashedPassword(email, hash, password) != PasswordVerificationResult.Failed; }
            catch (FormatException) { return false; }
        }

        public string RegisterUser(Student student)
        {
            try
            {
                if (!IsEmailAvailable(student.Email))
                    return "Bu e-posta zaten kayıtlı";

                if (string.IsNullOrEmpty(student.Password) || student.Password.Length < 10 || student.Password.Length > 128)
                    return "Parola 10–128 karakter olmalıdır.";
                student.Password = Hasher.HashPassword(student.Email, student.Password);
                if (student.Email.EndsWith("@ogrenci.artvin.edu.tr"))
                {
                    // E-posta adresinde "@" öncesi öğrenci numarası olmalıdır.
                    var prefix = student.Email.Split('@')[0];
                    if (!int.TryParse(prefix, out int studentNumber))
                    {
                        return "Geçersiz öğrenci numarası formatı";
                    }
                    student.StudentId = studentNumber;  // Öğrenci numarasını ID olarak atıyoruz
                    _context.Students.Add(student);
                }
                else if (student.Email.EndsWith("@artvin.edu.tr"))
                {
                    var teacher = new Teacher
                    {
                        Email = student.Email,
                        Password = student.Password,
                        FullName = student.FullName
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
                return "Kayıt tamamlanamadı.";
            }
        }

        public int SendCode(string email)
        {
            try
            {
                var code = RandomNumberGenerator.GetInt32(100000, 1000000);
                var smtpUser = Environment.GetEnvironmentVariable("SMTP_USER");
                var smtpPassword = Environment.GetEnvironmentVariable("SMTP_APP_PASSWORD");
                if (string.IsNullOrWhiteSpace(smtpUser) || string.IsNullOrWhiteSpace(smtpPassword)) return 0;
                var message = new MimeMessage();

                message.From.Add(new MailboxAddress("Attendance", smtpUser));
                message.To.Add(new MailboxAddress("Kullanıcı", email));
                message.Subject = "Doğrulama Kodu";
                message.Body = new TextPart("plain")
                {
                    Text = $"Doğrulama kodunuz: {code}"
                };

                using var client = new SmtpClient();
                client.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                client.Authenticate(smtpUser, smtpPassword);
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
            return !_context.Students.Any(s => s.Email == email) &&
                   !_context.Teachers.Any(t => t.Email == email);
        }
        
        public string GetUserName(string email)
        {
            var student = _context.Students.FirstOrDefault(s => s.Email == email);
            if (student != null)
                return student.FullName;
            var teacher = _context.Teachers.FirstOrDefault(t => t.Email == email);
            return teacher?.FullName;
        }
    }
}
