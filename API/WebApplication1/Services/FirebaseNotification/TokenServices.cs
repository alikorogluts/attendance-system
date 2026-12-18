using System.Linq; // LINQ metodları için
using Microsoft.EntityFrameworkCore; // EF Core metotları için
using System.Threading.Tasks;
using WepApi.Context;
using WepApi.Entities;

namespace WepApi.Services.FirebaseNotification
{
    public class TokenServices
    {
        private readonly ApplicationDbContext _context;

        public TokenServices(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public async Task<bool> SaveToken(int studentId, string token)
        {
            var existing = _context.StudentFCMTokens.FirstOrDefault(x => x.Token == token);

            if (existing != null)
            {
                if (existing.StudentId != studentId)
                {
                    // Eski öğrenciye ait token'ı sil
                    _context.StudentFCMTokens.Remove(existing);
                }
                else
                {
                    // Zaten aynı öğrenciye ait token varsa, işlem yapma
                    return false;
                }
            }

            // Öğrencinin mevcut token sayısını kontrol et
            var studentTokenCount = _context.StudentFCMTokens.Count(x => x.StudentId == studentId);
            if (studentTokenCount >= 2)
            {
                // Token sayısı 2'yi geçti — en eskiyi sil
                var oldestToken = _context.StudentFCMTokens
                                            .Where(x => x.StudentId == studentId)
                                            .OrderBy(x => x.CreatedAt)
                                            .FirstOrDefault();

                if (oldestToken != null)
                {
                    _context.StudentFCMTokens.Remove(oldestToken); // En eski token'ı sil
                }
            }

            // Yeni token'ı ekle
            _context.StudentFCMTokens.Add(new StudentFCMToken
            {
                StudentId = studentId,
                Token = token,
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteToken(int studentId, string token)
        {
            // Silmek istenen token'ı bul
            var tokenToDelete = _context.StudentFCMTokens
                                        .FirstOrDefault(x => x.StudentId == studentId && x.Token == token);

            if (tokenToDelete == null)
            {
                // Token bulunamazsa işlem yapma
                return false;
            }

            // Token'ı veritabanından sil
            _context.StudentFCMTokens.Remove(tokenToDelete);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
