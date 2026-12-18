using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.UI.Context;
using AttendanceSystem.UI.Models;
using System.Text.Json;
using System.ComponentModel.DataAnnotations;

namespace AttendanceSystem.UI.Controllers
{
    [Authorize(Policy = "TeacherOnly")] // Yetkilendirme politikası
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CourseController(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }



        [HttpPost]
        public IActionResult RemoveStudent([FromBody] RemoveStudentRequest request)
        {
            try
            {
                var teacher = GetCurrentTeacher();
                if (teacher == null) return Json(new { success = false, message = "Yetkisiz işlem" });

                var studentLesson = _context.StudentLessons
                    .Include(sl => sl.Lesson)
                    .Include(sl => sl.Attendances) // Öğrencinin yoklamalarını da dahil ettik
                    .FirstOrDefault(sl => sl.Id == request.studentLessonId && sl.Lesson.TeacherId == teacher.TeacherId);

                if (studentLesson == null)
                    return Json(new { success = false, message = "Öğrenci bulunamadı veya yetkiniz yok." });

                // Önce öğrencinin yoklamalarını siliyoruz
                _context.Attendances.RemoveRange(studentLesson.Attendances);

                // Sonrasında öğrenci-derse kaydını siliyoruz
                _context.StudentLessons.Remove(studentLesson);
                _context.SaveChanges();

                // Güncellenmiş öğrenci sayısını hesaplıyoruz
                var newCount = _context.StudentLessons.Count(sl => sl.LessonId == studentLesson.LessonId);

                return Json(new { success = true, newCount = newCount });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "İşlem başarısız." });
            }
        }


        public class RemoveStudentRequest
        {
            public int studentLessonId { get; set; }
        }
        // Yeni eklenmesi gereken action
        public IActionResult GetStudentListPartial(int lessonId)
        {
            var lesson = _context.Lessons
                .Include(l => l.StudentLessons)
                .ThenInclude(sl => sl.Student)
                .FirstOrDefault(l => l.LessonId == lessonId && l.Teacher.Email == User.Identity!.Name);

            if (lesson == null) return Content("Ders bulunamadı");

            return PartialView("_StudentListPartial", lesson);
        }
       





        // Ders oluşturma sayfası
        public IActionResult Create()
        {
            return View(new Lesson());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,TotalWeeks,SessionsPerWeek,MaxAbsence")] Lesson model)
        {
            var teacher = GetCurrentTeacher();
            if (teacher == null)
            {
                return RedirectToLogin();
            }       

            ModelState.Remove(nameof(Lesson.Teacher));
            if (!ModelState.IsValid) return View(model);
            // Burada UniqueCode'yi oluşturuyoruz
            model.UniqueCode = GenerateUniqueCode();

            // Teacher bilgilerini modele ekliyoruz
            model.Teacher = teacher;
            model.TeacherId = teacher.TeacherId;

            // StudentLessons'ı boş bir liste olarak başlatıyoruz
            model.StudentLessons = new List<StudentLesson>();

            
                try
                {
                    _context.Lessons.Add(model);
                    _context.SaveChanges();

                    TempData["SuccessMessage"] = $"Ders oluşturuldu! Öğrenci Kodu: {model.UniqueCode}";
                    return RedirectToAction("TeacherDashboard");
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", "Veritabanı hatası.");
                   TempData["ErrorMessage"] = "Kayıt başarısız.";
                }
            

            // Hata durumunda tekrar gösteriyoruz
            return View(model);
        }


        public IActionResult TeacherDashboard()
        {
            var teacher = GetCurrentTeacher();
            if (teacher == null) return RedirectToLogin();

            var lessons = _context.Lessons
                .Include(l => l.StudentLessons)
                .Where(l => l.TeacherId == teacher.TeacherId)
                .ToList();

            return View(lessons);
        }

        #region Helper Methods

        private Teacher GetCurrentTeacher()
        {
            var email = User.Identity?.Name;
            return _context.Teachers
                  .Include(t => t.Lessons)
                  .FirstOrDefault(t => t.Email == email);
        }

        private IActionResult RedirectToLogin()
        {
            TempData["ErrorMessage"] = "Lütfen öğretmen olarak giriş yapın";
            return RedirectToAction("Login", "Account");
        }

        private string GenerateUniqueCode()
        {
            string code;
            do
            {
                const string chars = "ACDEFGHJKLMNPRTUVWXYZ234679"; // Karıştırılmış karakter seti
                
                code = new string(Enumerable.Repeat(chars, 6)
                    .Select(s => s[System.Security.Cryptography.RandomNumberGenerator.GetInt32(s.Length)]).ToArray());
            }
            while (_context.Lessons.Any(l => l.UniqueCode == code)); // Benzersizlik kontrolü

            return code;
        }

        [HttpPost]
        public IActionResult Delete([FromBody] JsonElement data)
        {
            try
            {
                int lessonId = data.GetProperty("lessonId").GetInt32();
                var teacher = GetCurrentTeacher();
                if (teacher == null) return Json(new { success = false, message = "Yetkisiz işlem" });

                var lesson = _context.Lessons
                    .Include(l => l.StudentLessons)
                        .ThenInclude(sl => sl.Attendances) // Önce yoklamalar için dahil ettik
                    .FirstOrDefault(l => l.LessonId == lessonId && l.TeacherId == teacher.TeacherId);

                if (lesson == null)
                    return Json(new { success = false, message = "Ders bulunamadı veya yetkiniz yok." });

                // Önce tüm yoklamaları siliyoruz
                foreach (var studentLesson in lesson.StudentLessons)
                {
                    _context.Attendances.RemoveRange(studentLesson.Attendances);
                }

                // Sonra öğrenci-derse kayıtlarını siliyoruz
                _context.StudentLessons.RemoveRange(lesson.StudentLessons);

                // En son dersi siliyoruz
                _context.Lessons.Remove(lesson);
                _context.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "İşlem başarısız." });
            }
        }



        public IActionResult GetAttendanceListPartial(int lessonId)
        {
            var lesson = _context.Lessons
                .Include(l => l.StudentLessons)
                .ThenInclude(sl => sl.Student)
                .Include(l => l.StudentLessons)
                .ThenInclude(sl => sl.Attendances)
                .FirstOrDefault(l => l.LessonId == lessonId && l.Teacher.Email == User.Identity!.Name);

            ViewBag.LessonId = lessonId;
            return PartialView("_AttendanceListPartial", lesson?.StudentLessons?.ToList());
        }
        [HttpPost]
        public IActionResult SaveAttendance([FromBody] AttendanceSubmitModel model)
        {
            try
            {
                // 1. Model validation
                if (model == null || !ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Geçersiz veri formatı!" });
                }

                // 2. Required field validations
                if (model.LessonId <= 0)
                {
                    return Json(new { success = false, message = "Geçersiz ders ID!" });
                }

                if (model.Attendances == null || !model.Attendances.Any())
                {
                    return Json(new { success = false, message = "Yoklama verisi bulunamadı!" });
                }

                // 3. Time validation
                if (!TimeSpan.TryParse(model.StartTime, out TimeSpan startTime))
                {
                    return Json(new { success = false, message = "Geçersiz başlangıç saati formatı!" });
                }

                // 4. Lesson validation
                var lesson = _context.Lessons
                    .Include(l => l.StudentLessons)
                    .FirstOrDefault(l => l.LessonId == model.LessonId && l.Teacher.Email == User.Identity!.Name);

                if (lesson?.StudentLessons == null || !lesson.StudentLessons.Any())
                {
                    return Json(new { success = false, message = "Ders veya öğrenci kayıtları bulunamadı!" });
                }

                // 5. Attendance processing
                foreach (var item in model.Attendances)
                {
                    // 5.1 Validate attendance item
                    if (item.Status == AttendanceStatus.Excused && string.IsNullOrWhiteSpace(item.Explanation))
                    {
                        return Json(new
                        {
                            success = false,
                            message = $"{item.StudentLessonId} ID'li öğrenci için açıklama zorunludur!"
                        });
                    }

                    // 5.2 Find student lesson
                    var studentLesson = lesson.StudentLessons
                        .FirstOrDefault(sl => sl.Id == item.StudentLessonId);

                    if (studentLesson == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = $"{item.StudentLessonId} ID'li öğrenci-ders kaydı bulunamadı!"
                        });
                    }

                    // 5.3 Create attendance record
                    var attendance = new Attendance
                    {
                        StudentId = studentLesson.StudentId, // StudentId'yi burada kullanın

                        StudentLessonId = item.StudentLessonId,
                        SessionDate = DateTime.Now,
                        LessonPeriod = model.LessonPeriod,
                        StartTime = startTime,
                        EndTime = startTime.Add(TimeSpan.FromMinutes(45 * model.LessonPeriod)),
                        Status = item.Status,
                        Explanation = item.Status == AttendanceStatus.Excused ? item.Explanation : null
                    };

                    // 5.4 Update absence count
                    if (item.Status == AttendanceStatus.Absent)
                    {
                        studentLesson.AbsenceCount += model.LessonPeriod;
                        studentLesson.AbsenceCount = Math.Max(studentLesson.AbsenceCount, 0); // Prevent negative values
                    }

                    _context.Attendances.Add(attendance);
                }

                // 6. Save changes
                _context.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = "Yoklama başarıyla kaydedildi!",
                    affectedStudents = model.Attendances.Count
                });
            }
            catch (DbUpdateException dbEx)
            {
                // Database specific errors
                return Json(new
                {
                    success = false,
                    message = "Veritabanı hatası."
                });
            }
            catch (Exception ex)
            {
                // General errors
                return Json(new
                {
                    success = false,
                    message = "Beklenmeyen hata."
                });
            }
        }

        public class AttendanceSubmitModel
        {
            [Required]
            [Range(1, int.MaxValue)]
            public int LessonId { get; set; }

            [Required]
            [Range(1, 4)]
            public int LessonPeriod { get; set; }

            [Required]
            [RegularExpression(@"^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$")]
            public string StartTime { get; set; }

            [Required]
            [MinLength(1)]
            public List<AttendanceItem> Attendances { get; set; }
        }

        public class AttendanceItem
        {
            [Required]
            [Range(1, int.MaxValue)]
            public int StudentLessonId { get; set; }
            public int StudentId { get; set; } // Yeni eklenen alan


            [Required]
            public AttendanceStatus Status { get; set; }

            [StringLength(500)]
            public string Explanation { get; set; }
        }

        #endregion




    }
}