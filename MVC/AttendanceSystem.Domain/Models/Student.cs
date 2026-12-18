using AttendanceSystem.Domain.Models;

namespace AttendanceSystem.Domain.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        // Derslerle Many-to-Many ilişki
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
