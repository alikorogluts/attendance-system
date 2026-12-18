using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WepApi.Context;
using WepApi.Entities;

namespace WepApi.Controllers;

[ApiController, Route("api/[controller]"), Authorize(Roles = "Student")]
public sealed class StudentController(ApplicationDbContext db) : ControllerBase
{
    private int StudentId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("GetMyLesson")]
    public async Task<IActionResult> GetMyLesson(CancellationToken token)
    {
        var lessons = await db.StudentLessons.AsNoTracking()
            .Where(x => x.StudentId == StudentId).OrderBy(x => x.Lesson.Name)
            .Select(x => new { StudentLessonId = x.Id, x.Lesson.Name, x.Lesson.TotalWeeks,
                x.Lesson.MaxAbsence, x.AbsenceCount })
            .ToListAsync(token);
        return Ok(lessons);
    }

    public record Enrollment(string UniqueCode);

    [HttpPost("RegisterLesson"), EnableRateLimiting("account")]
    public async Task<IActionResult> RegisterLesson(Enrollment input, CancellationToken token)
    {
        var code = input.UniqueCode?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(code) || code.Length > 16) return BadRequest();
        // Hold the membership check and insert together on SQL Server.
        await using var transaction = db.Database.IsRelational()
            ? await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, token)
            : null;
        var matches = await db.Lessons.Where(x => x.UniqueCode == code)
            .Select(x => x.LessonId).Take(2).ToListAsync(token);
        if (matches.Count != 1) return NotFound();
        var lessonId = matches[0];
        if (await db.StudentLessons.AnyAsync(x => x.StudentId == StudentId && x.LessonId == lessonId, token))
            return Conflict();
        var enrollment = new StudentLesson { StudentId = StudentId, LessonId = lessonId };
        db.StudentLessons.Add(enrollment);
        await db.SaveChangesAsync(token);
        if (transaction != null) await transaction.CommitAsync(token);
        return Ok(new { StudentLessonId = enrollment.Id });
    }

    [HttpGet("GetStudentMyLessonDetails")]
    public async Task<IActionResult> Details(int studentLessonId, CancellationToken token)
    {
        var result = await db.StudentLessons.AsNoTracking()
            .Where(x => x.Id == studentLessonId && x.StudentId == StudentId)
            .Select(x => new {
                Rows = x.Attendances.Where(a => !a.IsDeleted && a.StudentId == StudentId)
                    .OrderByDescending(a => a.SessionDate).ThenBy(a => a.StartTime)
                    .Select(a => new { a.SessionDate, a.LessonPeriod, a.StartTime, a.EndTime,
                        a.Status, a.Explanation }).ToList()
            }).SingleOrDefaultAsync(token);
        if (result == null) return NotFound();
        return Ok(result.Rows.Select(a => new { a.SessionDate, a.LessonPeriod, a.StartTime,
            a.EndTime, Status = a.Status.ToString(), a.Explanation }));
    }
}
