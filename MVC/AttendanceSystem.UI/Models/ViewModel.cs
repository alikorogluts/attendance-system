using AttendanceSystem.UI.Models;

public class AttendanceViewModel
{
    public Lesson Lesson { get; set; }
    public DateTime SessionDate { get; set; }
    public TimeSpan StartTime { get; set; } = new TimeSpan(9, 0, 0);
    public TimeSpan EndTime { get; set; } = new TimeSpan(10, 0, 0);
}

public class AttendanceSubmitModel
{
    public int LessonId { get; set; }

    public DateTime SessionDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public List<StudentAttendance> Attendances { get; set; }
}

public class StudentAttendance
{
    public int StudentLessonId { get; set; }
    public AttendanceStatus Status { get; set; }
}

public class LessonAttendancesViewModel
{
    public int LessonId { get; set; }
    public string LessonName { get; set; }
    public List<SessionAttendancesViewModel> Sessions { get; set; }
}

public class SessionAttendancesViewModel
{
    public DateTime SessionDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public List<Attendance> Attendances { get; set; }
}

