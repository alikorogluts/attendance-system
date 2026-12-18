using Microsoft.AspNetCore.Mvc;
using AttendanceSystem.UI.Models;
using AttendanceSystem.UI.Services;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.UI.Context;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace AttendanceSystem.UI.Controllers
{
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("account")]
    public class AccountController : Controller
    {
        private readonly LoginServices _services;
        private const string _verificationCodeKey = "VerificationCode";
        private const string _emailKey = "VerificationEmail";
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;




        public AccountController(LoginServices services, ApplicationDbContext context , IHttpContextAccessor httpContextAccessor)
        {
            _services = services;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // Giriş Sayfası
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            email = (email ?? "").Trim().ToLowerInvariant();
            int result = _services.LoginCheck(email, password);

            switch (result)
            {
                case 2: // Öğrenci
                    HttpContext.Session.SetString("UserEmail", email);
                    var studentClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, email), // Öğrenci için email
                new Claim("IsTeacher", "false"),    // Öğrenci olduğuna dair claim
                new Claim("UserType", "Öğrenci")      // Ek: Öğrenci olduğunu belirtir
            };
                    var studentClaimsIdentity = new ClaimsIdentity(studentClaims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var studentClaimsPrincipal = new ClaimsPrincipal(studentClaimsIdentity);

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, studentClaimsPrincipal);
                    _httpContextAccessor.HttpContext.Session.SetString("UserName", _services.GetUserName(email));

                    
                    return RedirectToAction("StudentDashboard", "Student");

                case 3: // Öğretim Görevlisi
                    HttpContext.Session.SetString("UserEmail", email);
                    var teacher = GetTeacherByEmail(email); // Öğretmeni al

                    var teacherClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, teacher.Email), // Öğretmenin email'i
                new Claim("IsTeacher", "true") // Öğretmen olduğuna dair claim
            };
                    var teacherClaimsIdentity = new ClaimsIdentity(teacherClaims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var teacherClaimsPrincipal = new ClaimsPrincipal(teacherClaimsIdentity);

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, teacherClaimsPrincipal);
                    _httpContextAccessor.HttpContext.Session.SetString("UserName", _services.GetUserName(email));

                    return RedirectToAction("TeacherDashboard", "Course");

                default:
                    ModelState.AddModelError("", "Geçersiz kimlik bilgileri");
                    TempData["ErrorMessage"] = "Hatalı kimlik bilgileri"; // Hata mesajını TempData'ya ekle
                    return View();
            }
        }

        // Kayıt Sayfası
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register([Bind("FullName,Email,Password,RePassword")] Student student)
        {
            student.Email = (student.Email ?? "").Trim().ToLowerInvariant();
            if (!ModelState.IsValid || !System.Net.Mail.MailAddress.TryCreate(student.Email, out var address)
                || address.Address != student.Email || (address.Host != "artvin.edu.tr" && address.Host != "ogrenci.artvin.edu.tr")
                || student.Password.Length is < 10 or > 128) return View(student);
            if (HttpContext.Session.GetString("CodeSentAt") is string sent && long.TryParse(sent, out long last)
                && DateTimeOffset.UtcNow.ToUnixTimeSeconds() - last < 60) return StatusCode(429);

            if (student.Password != student.RePassword)
            {
                ModelState.AddModelError("", "Şifreler eşleşmiyor");
                return View(student);
            }

            int code = _services.SendCode(student.Email);
            if (code == 0)
            {
                ModelState.AddModelError("", "Doğrulama kodu gönderilemedi");
                return View(student);
            }

            HttpContext.Session.SetString(_emailKey, student.Email);
            HttpContext.Session.SetInt32(_verificationCodeKey, code);
            HttpContext.Session.SetString("PendingStudent", JsonConvert.SerializeObject(student));
            HttpContext.Session.SetString("CodeSentAt", DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString());
            HttpContext.Session.SetInt32("CodeAttempts", 5);

            return RedirectToAction("Verify");
        }

        // Doğrulama Sayfası
        public IActionResult Verify() => View();

        [HttpPost]
        public IActionResult Verify(int code)
        {
            var storedCode = HttpContext.Session.GetInt32(_verificationCodeKey);
            var email = HttpContext.Session.GetString(_emailKey);
            var studentJson = HttpContext.Session.GetString("PendingStudent");
            var attempts = HttpContext.Session.GetInt32("CodeAttempts") ?? 0;
            if (attempts <= 0 || !long.TryParse(HttpContext.Session.GetString("CodeSentAt"), out long last) || DateTimeOffset.UtcNow.ToUnixTimeSeconds() - last >= 300) return RedirectToAction("Register");

            if (storedCode == null || email == null || studentJson == null)
                return RedirectToAction("Register");

            if (code != storedCode)
            {
                HttpContext.Session.SetInt32("CodeAttempts", attempts - 1);
                ModelState.AddModelError("", "Geçersiz doğrulama kodu");
                return View();
            }

            HttpContext.Session.Remove(_verificationCodeKey);
            HttpContext.Session.Remove("PendingStudent");
            var student = JsonConvert.DeserializeObject<Student>(studentJson);
            if (student == null) return RedirectToAction("Register");
            var result = _services.RegisterUser(student);

            if (result.Contains("başarıyla"))
            {
                HttpContext.Session.Remove(_verificationCodeKey);
                HttpContext.Session.Remove(_emailKey);
                return RedirectToAction("Login");
            }

            ModelState.AddModelError("", result);
            return View();
        }

        [HttpGet]
        public IActionResult ResendCode() => RedirectToAction("Register");
                private Teacher GetTeacherByEmail(string email)
        {
            return _context.Teachers.FirstOrDefault(t => t.Email == email); // Teachers tablosundan öğretmeni email ile buluyoruz
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }


        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
