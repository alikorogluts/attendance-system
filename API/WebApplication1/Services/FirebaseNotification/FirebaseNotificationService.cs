using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using WepApi.Context;

namespace WepApi.Services.FirebaseNotification
{
    public class FirebaseNotificationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly string _projectId;
        private readonly string _firebaseCredentialJson;

        public FirebaseNotificationService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;

            // appsettings.json'dan proje ID ve Firebase JSON bilgisi alınır
            _projectId = _configuration["FireBase:project_id"];
            _firebaseCredentialJson = JsonConvert.SerializeObject(_configuration.GetSection("FireBase").GetChildren()
                .ToDictionary(x => x.Key, x => x.Value));
        }

        public async Task<bool> SendNotificationAsync(string token, string title, string body)
        {
            try
            {
                // Google kimlik bilgisi JSON üzerinden oluşturulur
                var credential = GoogleCredential
                    .FromJson(_firebaseCredentialJson)
                    .CreateScoped("https://www.googleapis.com/auth/firebase.messaging");

                var accessToken = await credential.UnderlyingCredential.GetAccessTokenForRequestAsync();

                using var client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var message = new
                {
                    message = new
                    {
                        token,
                        notification = new
                        {
                            title,
                            body
                        }
                    }
                };

                var json = JsonConvert.SerializeObject(message);

                var response = await client.PostAsync(
                    $"https://fcm.googleapis.com/v1/projects/{_projectId}/messages:send",
                    new StringContent(json, Encoding.UTF8, "application/json")
                );

                if (!response.IsSuccessStatusCode)
                {
                    // Token başarısızsa veritabanından sil
                    var tokenEntity = _context.StudentFCMTokens.FirstOrDefault(x => x.Token == token);
                    if (tokenEntity != null)
                    {
                        _context.StudentFCMTokens.Remove(tokenEntity);
                        await _context.SaveChangesAsync();
                    }

                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Bildirim hatası: " + error);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Bildirim gönderim hatası: " + ex.Message);
                return false;
            }
        }
    }
}
