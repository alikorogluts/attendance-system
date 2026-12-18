using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WepApi.Context;
using WepApi.Dto.StudentDtos;
using WepApi.Entities;

namespace WepApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetMyLesson")]
        public IActionResult GetMyLesson(int studentId)
        {
            var lessons = _context.StudentLessons
                .Include(sl => sl.Lesson)
                .ThenInclude(sl => sl.StudentLessons)                
                .Where(sl => sl.StudentId == studentId)
                .Select(sl => new RegisterLessonDto
                {                    
                    StudentLessonId = sl.Id,
                    Name = sl.Lesson.Name,
                    TotalWeeks = sl.Lesson.TotalWeeks,
                    CompletedWeeks = sl.Lesson.CompletedWeeks,
                    MaxAbsence = sl.Lesson.MaxAbsence,
                    AbsenceCount = sl.AbsenceCount
                })
                .ToList();

            return Ok(lessons);
        }

        [HttpPost("RegisterLesson")]
        public async Task<IActionResult> RegisterLesson([FromBody] RegisterLessonRequestDto data)
        {
            if (data == null || string.IsNullOrEmpty(data.uniqueCode))
            {
                return BadRequest("Geçersiz giriş verileri.");
            }

            var lesson = await _context.Lessons
                .FirstOrDefaultAsync(l => l.UniqueCode == data.uniqueCode);

            if (lesson == null)
            {
                return NotFound("Ders bulunamadı.");
            }

            // Öğrencinin zaten kayıtlı olup olmadığını kontrol et
            var isAlreadyEnrolled = await _context.StudentLessons
                .AnyAsync(sl => sl.StudentId == data.studentId && sl.LessonId == lesson.LessonId);

            if (isAlreadyEnrolled)
            {
                return Conflict("Öğrenci zaten bu derse kayıtlı.");
            }

            var enrollment = new StudentLesson
            {
                StudentId = data.studentId,
                LessonId = lesson.LessonId,
                AbsenceCount = 0
            };

            _context.StudentLessons.Add(enrollment);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Ders kaydı başarılı."
            });

        }

        [HttpGet("GetStudentMyLessonDetails")]
        public async Task<IActionResult> GetStudentMyLessonDetails([FromQuery] GetStudentMyLessonDetailsRequestDto data)
        {
            if (data == null || data.StudentLessonId == 0)
            {
                return BadRequest("Geçersiz parametreler.");
            }

            var attendances = await _context.Attendances
                .Where(x => x.StudentLessonId == data.StudentLessonId) // Belirtilen StudentLessonId'ye ait tüm kayıtları çek
                .ToListAsync();

            if (attendances == null || !attendances.Any())
            {
                return NotFound("Derse ait yoklama kaydı bulunamadı.");
            }

            var sendDataList = attendances.Select(attendance => new GetStudentMyLessonDetailsDto
            {
                sessionDate = attendance.SessionDate,
                lessonPeriod = attendance.LessonPeriod,
                startTime = attendance.StartTime,
                endTime = attendance.EndTime,
                status = attendance.Status.ToString(),
                explanation = attendance.Explanation
            }).ToList();

            return Ok(sendDataList); // Tüm yoklama kayıtlarını JSON formatında döndür
        }
    }
}
