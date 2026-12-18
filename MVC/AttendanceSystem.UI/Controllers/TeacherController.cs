using AttendanceSystem.UI.Context;
using AttendanceSystem.UI.Models;
using AttendanceSystem.UI.Services;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using System.Security.Claims;

[Authorize(Policy = "TeacherOnly")]
public class TeacherController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly DocumentServices _documentServices;

    public TeacherController(ApplicationDbContext context, DocumentServices documentServices)
    {
        _context = context;
        _documentServices = documentServices;
    }

    // Ders seçim ekranı
    public IActionResult SelectLesson()
    {
        var teacherId = GetCurrentTeacherId().TeacherId;
        var lessons = _context.Lessons
            .Include(l => l.StudentLessons)
            .ThenInclude(sl => sl.Student)
            .Where(l => l.TeacherId == teacherId)
            .ToList();

        return View(lessons);
    }

    // Yoklama alma ekranı
    public IActionResult TakeAttendance(int lessonId)
    {
        var lesson = _context.Lessons
            .Include(l => l.StudentLessons)
            .ThenInclude(sl => sl.Student)
            .Include(l => l.StudentLessons)
            .ThenInclude(sl => sl.Attendances)
            .FirstOrDefault(l => l.LessonId == lessonId && l.Teacher.Email == User.Identity!.Name);

        if (lesson == null) return NotFound();
        var viewModel = new AttendanceViewModel
        {
            Lesson = lesson,
            SessionDate = DateTime.Now
        };

        return View(viewModel);
    }

    

    private Teacher GetCurrentTeacherId()
    {
        var teacherEmail = User.Identity?.Name;
        var teacher = _context.Teachers.FirstOrDefault(t => t.Email == teacherEmail);

        // Kimlik doğrulama mantığı
        return teacher; // Örnek değer
    }





    // YOKLAMA LİSTESİ
    public IActionResult ManageAttendances()
    {
        var teacher = GetCurrentTeacherId();
        if (teacher == null)
            return RedirectToLogin();

        var viewModel = _context.Lessons
            .Where(l => l.TeacherId == teacher.TeacherId)
            .Include(l => l.StudentLessons)
                .ThenInclude(sl => sl.Attendances)
                    .ThenInclude(a => a.Student)
            .Select(l => new LessonAttendancesViewModel
            {
                LessonId = l.LessonId,
                LessonName = l.Name,
                Sessions = l.StudentLessons
                    .SelectMany(sl => sl.Attendances)
                    .GroupBy(a => new { SessionDate = a.SessionDate.Date, a.StartTime, a.EndTime })
                    .OrderByDescending(g => g.Key.SessionDate)
                    .ThenBy(g => g.Key.StartTime)
                    .Select(g => new SessionAttendancesViewModel
                    {
                        SessionDate = g.Key.SessionDate,
                        StartTime = g.Key.StartTime,
                        EndTime = g.Key.EndTime,
                        Attendances = g.ToList()
                    })
                    .ToList()
            })
            .ToList();

        return View(viewModel);
    }


    // SaveAttendance method - Update absence count based on duration
    [HttpPost]
    public IActionResult SaveAttendance([FromBody] AttendanceSubmitModel model)
    {
        var sessionDate = model.SessionDate.Date;

        foreach (var studentAttendance in model.Attendances)
        {
            var studentLesson = _context.StudentLessons
                .FirstOrDefault(sl => sl.Id == studentAttendance.StudentLessonId && sl.LessonId == model.LessonId && sl.Lesson.Teacher.Email == User.Identity!.Name);

            if (studentLesson != null)
            {
                var attendance = _context.Attendances
                    .FirstOrDefault(a => a.StudentLessonId == studentAttendance.StudentLessonId
                                      && a.SessionDate == sessionDate);

                if (attendance == null)
                {
                    attendance = new Attendance
                    {
                        StudentLessonId = studentAttendance.StudentLessonId,
                        SessionDate = sessionDate,
                        StartTime = model.StartTime,
                        EndTime = model.EndTime,
                        Status = studentAttendance.Status
                    };
                    _context.Attendances.Add(attendance);

                    // 📌 Yoklama süresi ve devamsızlık güncellemesi
                    if (studentAttendance.Status == AttendanceStatus.Absent)
                    {
                        var duration = (model.EndTime - model.StartTime).TotalHours;
                        studentLesson.AbsenceCount += (int)duration;
                    }
                }
                else
                {
                    var oldStatus = attendance.Status;
                    var oldDuration = (attendance.EndTime - attendance.StartTime).TotalHours;
                    var newDuration = (model.EndTime - model.StartTime).TotalHours;

                    // 📌 Güncellemeleri uygula
                    attendance.StartTime = model.StartTime;
                    attendance.EndTime = model.EndTime;
                    attendance.Status = studentAttendance.Status;

                    // 📌 Devamsızlık süresini düzelt
                    if (oldStatus == AttendanceStatus.Absent)
                    {
                        studentLesson.AbsenceCount -= (int)oldDuration;
                    }
                    if (studentAttendance.Status == AttendanceStatus.Absent)
                    {
                        studentLesson.AbsenceCount += (int)newDuration;
                    }
                }
            }
        }

        _context.SaveChanges(); // 📌 Veritabanına kaydet

        // 📌 📄 PDF Raporu Oluştur
        var lesson = _context.Lessons
            .Include(l => l.StudentLessons)
                .ThenInclude(sl => sl.Student)
            .Include(l => l.StudentLessons)
                .ThenInclude(sl => sl.Attendances)
            .FirstOrDefault(l => l.LessonId == model.LessonId && l.Teacher.Email == User.Identity!.Name);

        if (lesson == null)
        {
            return Json(new { success = false, message = "Ders bulunamadı." });
        }

        
        

        return Json(new { success = true });
    }


    
    public class UpdateAttendanceRequest
    {
        public int AttendanceId { get; set; }
        public string Status { get; set; }
        public string Explanation { get; set; }
    }




    [HttpPost]
    public IActionResult DeleteAttendance(int attendanceId)
    
    {
        var attendance = _context.Attendances
             .Include(a => a.StudentLesson)
             .FirstOrDefault(a => a.AttendanceId == attendanceId && a.StudentLesson.Lesson.Teacher.Email == User.Identity!.Name);

        if (attendance != null)
        {
            if (attendance.Status == AttendanceStatus.Absent)
            {
                var duration = (attendance.EndTime - attendance.StartTime).TotalHours;
                attendance.StudentLesson.AbsenceCount -= (int)duration+1;
            }

            _context.Attendances.Remove(attendance);
            _context.SaveChanges();
            return Json(new { success = true });
        }

        return Json(new { success = false, error = "Silinecek yoklama kaydı bulunamadı." });
    }



    // Controller Düzeltmeleri
    [HttpPost]
    public IActionResult UpdateAttendance([FromBody] UpdateAttendanceRequest request)
    {
        var attendance = _context.Attendances
                            .Include(a => a.StudentLesson)
                            .FirstOrDefault(a => a.AttendanceId == request.AttendanceId && a.StudentLesson.Lesson.Teacher.Email == User.Identity!.Name);

        if (attendance == null)
            return Json(new { success = false, error = "Kayıt bulunamadı!" });

        if (request.Status == "Excused" && string.IsNullOrWhiteSpace(request.Explanation))
            return Json(new { success = false, error = "Açıklama zorunlu!" });

        if (!Enum.TryParse<AttendanceStatus>(request.Status, out var newStatus) || !Enum.IsDefined(newStatus))
            return Json(new { success = false, error = "Geçersiz durum!" });

        var duration = (int)(attendance.EndTime - attendance.StartTime).TotalHours + 1;

        // Eski durumu kontrol et
        if (attendance.Status == AttendanceStatus.Absent && newStatus != AttendanceStatus.Absent)
            attendance.StudentLesson.AbsenceCount -= duration;
        else if (attendance.Status != AttendanceStatus.Absent && newStatus == AttendanceStatus.Absent)
            attendance.StudentLesson.AbsenceCount += duration;

        attendance.Status = newStatus;
        attendance.Explanation = newStatus == AttendanceStatus.Excused ? request.Explanation : null;

        _context.SaveChanges();
        return Json(new { success = true });
    }

    [HttpPost]
    public IActionResult DeleteAttendanceGroup([FromBody] BulkDeleteRequest request)
    {
        try
        {
            var attendances = _context.Attendances
                .Include(a => a.StudentLesson)
                .Where(a => a.StudentLesson.LessonId == request.LessonId && a.StudentLesson.Lesson.Teacher.Email == User.Identity!.Name &&
                            a.SessionDate.Date == request.SessionDate.Date &&
                            a.StartTime == request.StartTime &&
                            a.EndTime == request.EndTime)
                .ToList();

            foreach (var attendance in attendances)
            {
                if (attendance.Status == AttendanceStatus.Absent)
                {
                    var duration = (int)(attendance.EndTime - attendance.StartTime).TotalHours + 1;
                    attendance.StudentLesson.AbsenceCount -= duration;
                }
            }

            _context.Attendances.RemoveRange(attendances);
            _context.SaveChanges();

            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = "İşlem başarısız." });
        }
    }

    public class BulkDeleteRequest
    {
        public int LessonId { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }







    // EXCEL RAPORU
    public IActionResult ExportAttendanceToExcel(int lessonId)
    {
        var lesson = _context.Lessons
            .Include(l => l.StudentLessons)
                .ThenInclude(sl => sl.Attendances)
            .Include(l => l.StudentLessons)
                .ThenInclude(sl => sl.Student)
            .FirstOrDefault(l => l.LessonId == lessonId && l.Teacher.Email == User.Identity!.Name);

        if (lesson == null) return NotFound();
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Yoklama Raporu");

        // Başlıklar
        worksheet.Cell(1, 1).Value = "Öğrenci";
        worksheet.Cell(1, 2).Value = "Tarih";
        worksheet.Cell(1, 3).Value = "Durum";
        worksheet.Cell(1, 4).Value = "Açıklama";
        worksheet.Cell(1, 5).Value = "Son Düzenlenme";

        // Veriler
        int row = 2;
        foreach (var studentLesson in lesson.StudentLessons)
        {
            foreach (var attendance in studentLesson.Attendances)
            {
                worksheet.Cell(row, 1).Value = studentLesson.Student.FullName;
                worksheet.Cell(row, 2).Value = attendance.SessionDate.ToString("dd.MM.yyyy");
                worksheet.Cell(row, 3).Value = GetStatusText(attendance.Status);
                worksheet.Cell(row, 4).Value = attendance.Explanation;
                worksheet.Cell(row, 5).Value = attendance.ModifiedDate?.ToString("g");
                row++;
            }
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"{lesson.Name}_Yoklama_Raporu.xlsx");
    }

    #region Yardımcı Metodlar
   

    private IActionResult RedirectToLogin() => RedirectToAction("Login", "Account");

    private string GetStatusText(AttendanceStatus status) => status switch
    {
        AttendanceStatus.Present => "Katıldı",
        AttendanceStatus.Absent => "Katılmadı",
        AttendanceStatus.Excused => "İzinli",
        _ => "Bilinmiyor"
    };
    #endregion

}