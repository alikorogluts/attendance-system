using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AttendanceSystem.UI.Models
{
    public class Teacher
    {
        [Key]
        public int TeacherId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = "Öğretmen Adı";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "ogretmen@mail.com";

        [Required]
        [DataType(DataType.Password)]
        [System.Text.Json.Serialization.JsonIgnore]
        public string Password { get; set; } = string.Empty;

        // Navigation Property
        public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}