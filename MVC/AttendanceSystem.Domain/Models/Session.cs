using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttendanceSystem.Domain.Models
{
    public  class Session
    {

        public int SessionId { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public DateTime SessionDate { get; set; }
        public int Duration { get; set; } // Örneğin, dakika veya saat cinsinden süre

        public ICollection<Attendance> Attendances { get; set; }
    }
}
