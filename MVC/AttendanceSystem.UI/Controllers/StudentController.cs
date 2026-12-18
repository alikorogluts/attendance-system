using AttendanceSystem.UI.Context;
using AttendanceSystem.UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;



[Authorize(Policy = "StudentOnly")] // Yetkilendirme politikası
public class StudentController : Controller
{
    private readonly ApplicationDbContext _context;

    public StudentController(ApplicationDbContext context)
    {
        _context = context;
    }

    
    public IActionResult StudentDashboard()
    {
        var studentId = GetCurrentStudentId();
        var student = _context.Students
            .Include(s => s.StudentLessons)
                .ThenInclude(sl => sl.Lesson)
            .Include(s => s.StudentLessons)
                .ThenInclude(sl => sl.Attendances)
            .FirstOrDefault(s => s.StudentId == studentId);

        return View(student);
    }
    public IActionResult StudentAttendance()
    {
        var studentId = GetCurrentStudentId();
        var student = _context.Students
            .Include(s => s.StudentLessons)
                .ThenInclude(sl => sl.Lesson)
            .Include(s => s.StudentLessons)
                .ThenInclude(sl => sl.Attendances)
            .FirstOrDefault(s => s.StudentId == studentId);

        return View(student);
    }
    [HttpPost]
    public IActionResult Enroll(string uniqueCode)
    {
        var lesson = _context.Lessons
            .FirstOrDefault(l => l.UniqueCode == uniqueCode);

        if (lesson == null)
        {
            TempData["ErrorMessage"] = "Geçersiz ders kodu!";
            return RedirectToAction("StudentDashboard");
        }

        var studentId = GetCurrentStudentId();

        if (_context.StudentLessons.Any(sl => sl.StudentId == studentId && sl.LessonId == lesson.LessonId))
        {
            TempData["ErrorMessage"] = "Zaten bu derse kayıtlısınız!";
            return RedirectToAction("StudentDashboard");
        }

        var enrollment = new StudentLesson
        {
            StudentId = studentId,
            LessonId = lesson.LessonId,
            AbsenceCount = 0
        };

        _context.StudentLessons.Add(enrollment);
        _context.SaveChanges();

        TempData["SuccessMessage"] = "Derse başarıyla kaydoldunuz!";
        return RedirectToAction("StudentDashboard");
    }

    private int GetCurrentStudentId()
    {
        // Oturumdan kullanıcı e-postasını alıyoruz
        var studentEmail = User.Identity?.Name;

        // Email boş veya null ise hata fırlat
        if (string.IsNullOrEmpty(studentEmail))
        {
            throw new Exception("Kullanıcı giriş yapmamış. Lütfen giriş yapınız.");
        }

        // Veritabanından öğrenciyi ara
        var student = _context.Students.FirstOrDefault(s => s.Email == studentEmail);

        if (student == null)
        {
            throw new Exception("Verilen e-posta ile eşleşen öğrenci bulunamadı.");
        }

        return student.StudentId;
    }

    public IActionResult GetAttendanceDetails(int studentLessonId)
    {
        var studentId = GetCurrentStudentId();
        var attendances = _context.Attendances
            .Include(a => a.Student)
            .Include(a => a.StudentLesson)
                .ThenInclude(sl => sl.Lesson)
            .Where(a => a.StudentLessonId == studentLessonId && a.StudentLesson.StudentId == studentId)
            .OrderByDescending(a => a.SessionDate)
            .ToList();

        return PartialView("_AttendanceDetails", attendances);
    }
}