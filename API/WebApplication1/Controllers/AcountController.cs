using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WepApi.Dto.AccountDtos;
using WepApi.Services;

namespace WepApi.Controllers;

[ApiController, Route("api/[controller]")]
public class AcountController(LoginServices accounts, AccessStore store, ICodeMailer mailer) : ControllerBase
{
    private static string Normalize(string email) => email.Trim().ToLowerInvariant();

    [HttpPost("Login"), EnableRateLimiting("account")]
    public IActionResult Login(LoginRequestsDto request)
    {
        var account = accounts.LoginCheck(Normalize(request.email), request.password);
        if (account == null) return Unauthorized();
        Response.Headers.CacheControl = "no-store";
        return Ok(new { role = account.Role, username = account.Name, email = account.Email,
            token = store.Issue(account.Email, account.Role, account.Id) });
    }

    [Authorize, HttpGet("CheckSession")]
    public IActionResult CheckSession() => Ok(new {
        message = "True", email = User.Identity!.Name,
        role = User.IsInRole("Teacher") ? "Teacher" : "Student"
    });

    [Authorize, HttpPost("Logout")]
    public IActionResult Logout()
    {
        store.Revoke(Request.Headers.Authorization.ToString()[7..]);
        return NoContent();
    }

    [HttpPost("Register"), EnableRateLimiting("account")]
    public IActionResult Register(RegisterRequestDto data)
    {
        data.email = Normalize(data.email);
        if (!store.Consume(data.email, data.code))
            return BadRequest(new { message = "Kod yanlış veya süresi dolmuş." });
        var result = accounts.RegisterUser(data);
        if (result != "Kayıt başarıyla tamamlandı") return BadRequest(new { message = result });
        return Ok(new { message = result });
    }

    [HttpPost("ForgetPassword"), EnableRateLimiting("account")]
    public async Task<IActionResult> ForgetPassword(SendCodeRequestDto request, CancellationToken token)
    {
        var email = Normalize(request.email);
        if (!ValidEmail(email)) return BadRequest();
        var code = store.Begin(email, "reset");
        if (code == null) return StatusCode(429);
        if (!accounts.IsEmailAvailable(email))
        {
            try { await mailer.Send(email, code, token); }
            catch (Exception) when (!token.IsCancellationRequested)
            {
                store.Consume(email, code, "reset");
                return StatusCode(503);
            }
        }
        return Ok(new { message = "Kayıtlı adreslere doğrulama kodu gönderilir." });
    }

    [HttpPost("ResetPassword"), EnableRateLimiting("account")]
    public IActionResult ResetPassword(ResetPasswordRequestDto request)
    {
        var email = Normalize(request.email);
        if (!ValidEmail(email) || !store.Consume(email, request.code, "reset"))
            return BadRequest(new { message = "Kod yanlış veya süresi dolmuş." });
        if (!accounts.ResetPassword(email, request.newPassword))
            return BadRequest(new { message = "Kod yanlış veya süresi dolmuş." });
        store.RevokeAll(email);
        return NoContent();
    }

    private static bool ValidEmail(string email) =>
        email.Length <= 254 && System.Net.Mail.MailAddress.TryCreate(email, out var address)
        && address.Address == email && (address.Host == "artvin.edu.tr" ||
            (address.Host == "ogrenci.artvin.edu.tr" && int.TryParse(address.User, out _)));

    [HttpPost("SendCode"), EnableRateLimiting("account")]
    public async Task<IActionResult> SendCode(SendCodeRequestDto request, CancellationToken token)
    {
        var email = Normalize(request.email);
        if (!ValidEmail(email))
            return BadRequest();
        var code = store.Begin(email);
        if (code == null) return StatusCode(429);
        if (accounts.IsEmailAvailable(email))
        {
            try { await mailer.Send(email, code, token); }
            catch (Exception) when (!token.IsCancellationRequested)
            {
                store.Consume(email, code);
                return StatusCode(503);
            }
        }
        return Ok(new { message = "Uygun adreslere doğrulama kodu gönderilir." });
    }
}
