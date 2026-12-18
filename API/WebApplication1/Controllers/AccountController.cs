using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WepApi.Context;
using WepApi.Services;
using WepApi.Dto.AccountDtos;
using Microsoft.EntityFrameworkCore;
using WepApi.Services.FirebaseNotification;

namespace WepApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly LoginServices _services;
        private readonly TokenServices _tokenServices;

        public AccountController(ApplicationDbContext context, LoginServices services, TokenServices tokenServices)
        {
            _context = context;
            _services = services;
            _tokenServices = tokenServices;
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginRequestsDto loginRequests)
        {
            if (loginRequests == null || string.IsNullOrEmpty(loginRequests.email) || string.IsNullOrEmpty(loginRequests.password))
            {
                return BadRequest("E-posta ve şifre boş olamaz.");
            }

            int result = _services.LoginCheck(loginRequests.email, loginRequests.password);
            switch (result)
            {
                case 2: // Öğrenci
                     string Sname=_services.GetUserName(loginRequests.email).ToString();
                    var prefix = loginRequests.email.Split('@')[0];
                    if (int.TryParse(prefix, out int studentNumber))
                    {
                        var value = _tokenServices.SaveToken(studentNumber, loginRequests.token);
                    }

                    return Ok(new { role = "Student", message = "Giriş başarılı", username=$"{Sname}"});

                case 3: // Öğretim Görevlisi
                    string Tname =_services.GetUserName(loginRequests.email).ToString();
                    return Ok(new { role = "Teacher", message = "Giriş başarılı", username=$"{Tname}" });

                default:
                    return Unauthorized(new { message = "Kimlik bilgileri hatalı" });
            }
        }

        [HttpGet("CheckSession")]
        public IActionResult CheckSession(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest(new { message = "null" });
            }

            // Önce öğrenciyi ara
            var student = _context.Students.FirstOrDefault(x => x.Email == email);
            if (student != null)
            {
                return Ok(new { message = "True" ,role ="Student"});
            }

            // Eğer öğrenci bulunmazsa, öğretmeni ara
            var teacher = _context.Teachers.FirstOrDefault(x=>x.Email==email); ;
            if (teacher != null)
            {
                return Ok(new { message = "True" ,role ="Teacher" });
            }

            // Ne öğrenci ne de öğretmen bulunduğunda
            return BadRequest(new { message = "null" });
        }

        [HttpPost("Register")]
        public IActionResult Register([FromBody] RegisterRequestDto data)
        {

            string result = _services.RegisterUser(data);
            if (result == "Kayıt başarıyla tamamlandı")
            {
                return Ok(new { message = result });
            }
            else
            {
                return BadRequest(new { message = result });
            }
        }

        [HttpPost("SendCode")]
        public IActionResult SendCode([FromBody] SendCodeRequestDto data)  
        {
            if (string.IsNullOrEmpty(data.email))
            {
                return BadRequest("E-posta boş olamaz.");
            }
            // E-posta adresiyle ilgili işlemler yapılacak
            int kod =_services.SendCode(data.email);
            if (kod == 0)
            {
                return BadRequest(new { message = "Kayıtlı hesabınız bulunmaktadır" });
            }
            return Ok(new { message = "Kod gönderildi" ,code = kod});
        }
       
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutRequestDto request)
        {
            var prefix = request.Email.Split('@')[0];

            if (int.TryParse(prefix, out int studentNumber))
            {
                var tokenService = new TokenServices(_context);
                var result = await tokenService.DeleteToken(studentNumber, request.Token);

                if (result)
                    return Ok(new { message = "Oturum kapatıldı" });
                else
                    return BadRequest(new { message = "Token silinemedi" });
            }

            return BadRequest(new { message = "Geçersiz e-posta" });
        }

        [HttpPost("ForgetPassword")]
        public IActionResult ForgetPassword([FromBody] ForgetPasswordRequestDto data)
        {
            if (string.IsNullOrWhiteSpace(data.email))
            {
                return BadRequest(new { message = "E-posta boş olamaz." });
            }

            int result = _services.ForgetPassword(data.email);

            return result switch
            {
                0 => BadRequest(new { message = "Kayıtlı hesabınız bulunmamaktadır." }),
                -2 => StatusCode(500, new { message = "Şifre sıfırlama bağlantısı yapılandırılmamış." }),
                -1 => StatusCode(500, new { message = "Kod gönderilirken bir hata oluştu." }),
                1 => Ok(new { message = "Şifre sıfırlama kodu başarıyla gönderildi." }),
                _ => StatusCode(500, new { message = "Bilinmeyen bir hata oluştu." })
            };
        }



    }
}
