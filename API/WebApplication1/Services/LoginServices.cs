using WepApi.Entities;
using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.AspNetCore.Identity;
using System.Net.Mail;
using WepApi.Context;
using WepApi.Dto.AccountDtos;

namespace WepApi.Services
{
    public class LoginServices
    {
        private readonly ApplicationDbContext _context;

        public LoginServices(
            ApplicationDbContext context
            )
        {
            _context = context;
        }

        public int LoginCheck(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return 1;

            var student = _context.Students.FirstOrDefault(s => s.Email == email);
            if (student != null && AccountPassword.Verify(email, student.Password, password, out var studentHash))
            {
                if (studentHash != null)
                {
                    student.Password = studentHash;
                    _context.SaveChanges();
                }
                return 2;
            }

            var teacher = _context.Teachers.FirstOrDefault(t => t.Email == email);
            if (teacher != null && AccountPassword.Verify(email, teacher.Password, password, out var teacherHash))
            {
                if (teacherHash != null)
                {
                    teacher.Password = teacherHash;
                    _context.SaveChanges();
                }
                return 3;
            }

            return 1;
        }

        public string RegisterUser(RegisterRequestDto data)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(data.email) || string.IsNullOrWhiteSpace(data.password))
                    return "E-posta ve parola zorunludur.";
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
                        Password = AccountPassword.Hash(data.email, data.password),
                        FullName = data.fullName
                    };

                    _context.Students.Add(student);
                }
                else if (data.email.EndsWith("@artvin.edu.tr"))
                {
                    var teacher = new Teacher
                    {
                        Email = data.email,
                        Password = AccountPassword.Hash(data.email, data.password),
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
                var smtpUser = Environment.GetEnvironmentVariable("SMTP_USER");
                var smtpPassword = Environment.GetEnvironmentVariable("SMTP_APP_PASSWORD");
                if (string.IsNullOrWhiteSpace(smtpUser) || string.IsNullOrWhiteSpace(smtpPassword))
                    return 0;
                var code = System.Security.Cryptography.RandomNumberGenerator.GetInt32(100000, 1000000);
                var message = new MimeMessage();

                message.From.Add(new MailboxAddress("Attendance", smtpUser));
                message.To.Add(new MailboxAddress("Kullanıcı", email));
                message.Subject = "Doğrulama Kodu";
                message.Body = new TextPart("plain")
                {
                    Text = $"Doğrulama kodunuz: {code}"
                };

                using var client = new MailKit.Net.Smtp.SmtpClient();
                client.Connect("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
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
    }
}
