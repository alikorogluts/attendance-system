using System.Net.Http;
using System.Threading.Tasks;
using ForgetPasswordSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ForgetPasswordSite.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _baseUrl;


        public HomeController(IHttpClientFactory factory, IOptions<ApiSettings> apiSettings)
        {
            _httpClient = factory.CreateClient();
            _apiKey = apiSettings.Value.ApiKey;
            _baseUrl = (apiSettings.Value.BaseUrl ?? "https://localhost:7223").TrimEnd('/');

        }

        public IActionResult ErrorPage()
        {
            return View();
        }
        public IActionResult SuccesPage()
        {
            return View();
        }

        // Bu metot, yalnızca geçerli kodla erişilebilecek.
        [HttpGet("Home/Index/{code}")]
        public async Task<IActionResult> Index(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return RedirectToAction("ErrorPage");
            }

            string apiUrl = $"{_baseUrl}/api/ForgetPasswordWebSites/verify-reset-code?code={code}";

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, apiUrl);
                request.Headers.Add("X-API-KEY", _apiKey); // Doğru başlık burada

                HttpResponseMessage response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    TempData["ErrorMessage"] = "Kod geçersiz veya süresi dolmuş.";
                    return RedirectToAction("ErrorPage");
                }

                TempData["SuccessMessage"] = "Kod doğrulandı. Şifre değişikliği işleminize devam edebilirsiniz.";
                TempData["Code"] = code;
                return View();
            }
            catch (HttpRequestException)
            {
                TempData["ErrorMessage"] = "Sunucuya bağlanırken hata oluştu.";
                return RedirectToAction("ErrorPage");
            }
        }
        // Şifre değiştirme işlemi
        [HttpPost("Home/ResetPassword")]
        public async Task<IActionResult> ResetPassword(string code, string newPassword)
        {
            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(newPassword))
            {
                TempData["ErrorMessage"] = "Kod ve yeni şifre gereklidir.";
                return RedirectToAction("ErrorPage");
            }

            string apiUrl = $"{_baseUrl}/api/ForgetPasswordWebSites/reset-password?code={code}&newPassword={newPassword}";

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, apiUrl);
                request.Headers.Add("X-API-KEY", _apiKey); // Doğru başlık burada
                request.Content = null; // Gerekirse body eklenebilir

                HttpResponseMessage response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    TempData["ErrorMessage"] = "Şifre değiştirme işlemi başarısız.";
                    return RedirectToAction("ErrorPage");
                }

                TempData["SuccessMessage"] = "Şifre başarıyla değiştirildi.";
                return RedirectToAction("SuccesPage");
            }
            catch (HttpRequestException)
            {
                TempData["ErrorMessage"] = "Sunucuya bağlanırken hata oluştu.";
                return RedirectToAction("ErrorPage");
            }
        }
    }
}
