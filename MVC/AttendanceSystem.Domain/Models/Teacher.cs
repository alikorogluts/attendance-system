using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttendanceSystem.Domain.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }

        // Identity üzerinden gelen kullanıcı bilgisi ile ilişkilendirme
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
