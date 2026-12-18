using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WepApi.Context;
using WepApi.Entities;
using WepApi.Services.ForgetPasswordSiteService;

namespace WepApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ForgetPasswordWebSitesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailSenderServices _emailSenderServices;
        public ForgetPasswordWebSitesController(ApplicationDbContext context, EmailSenderServices emailSenderServices)
        {
            _context = context;
            _emailSenderServices = emailSenderServices;
        }

        [HttpGet("verify-reset-code")]
        public IActionResult VerifyResetCode(string code)
        {
            if (string.IsNullOrEmpty(code))
                return BadRequest(new { success = false, message = "Kod gerekli." });

            // Öğrenci veya Öğretmen tablosunda kodu kontrol et
            var resetEntry = _context.Students
                .FirstOrDefault(x => x.ForgetPasswordCode == code && x.ForgetPasswordCodeDate > DateTime.UtcNow)
                ?? (object?)_context.Teachers
                .FirstOrDefault(x => x.ForgetPasswordCode == code && x.ForgetPasswordCodeDate > DateTime.UtcNow);

            if (resetEntry == null)
                return NotFound(new { success = false, message = "Kod geçersiz veya süresi dolmuş." });

            return Ok(new { success = true });
        }
        [HttpPost("reset-password")]
        public IActionResult ResetPassword(string code, string newPassword)
        {
            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(newPassword))
                return BadRequest(new { success = false, message = "Kod ve yeni şifre gereklidir." });

            // Öğrenci veya Öğretmen tablosunda kodu kontrol et
            var student = _context.Students.FirstOrDefault(x => x.ForgetPasswordCode == code);
            var teacher = _context.Teachers.FirstOrDefault(x => x.ForgetPasswordCode == code);

            if (student == null && teacher == null)
                return NotFound(new { success = false, message = "Kod geçersiz veya süresi dolmuş." });

            string email = "";
            string fullName = "";

            if (student != null)
            {
                student.Password = newPassword;
                student.ForgetPasswordCode = null;
                student.ForgetPasswordCodeDate = DateTime.MinValue;
                email = student.Email;
                fullName = student.FullName;
            }
            else if (teacher != null)
            {
                teacher.Password = newPassword;
                teacher.ForgetPasswordCode = null;
                teacher.ForgetPasswordCodeDate = DateTime.MinValue;
                email = teacher.Email;
                fullName = teacher.FullName;
            }

            _context.SaveChanges();

            // Bilgilendirici e-posta gönderimi
            var sendResult = _emailSenderServices.SendPasswordChangedEmail(email, fullName);
            if (sendResult != 1)
            {
                // Hata durumunda loglanabilir ama kullanıcıya hatayı göstermeye gerek yok
                Console.WriteLine("Şifre değişikliği e-postası gönderilemedi.");
            }

            return Ok(new { success = true, message = "Şifre başarıyla güncellendi." });
        }

    }
}