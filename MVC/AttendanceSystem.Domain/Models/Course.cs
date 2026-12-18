using AttendanceSystem.Domain.Models;

namespace AttendanceSystem.Domain.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; } // Benzersiz ders kodu
        public int TotalHours { get; set; }
        public int MaxAbsences { get; set; }

        // İlişkiler
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; }

        // Öğrenciler ile Many-to-Many ilişki
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        // Yoklamalar
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
