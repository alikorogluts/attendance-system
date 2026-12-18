using AttendanceSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttendanceSystem.Business_.DAL.Repositories
{
    public interface ICourseRepository
    {
        Task<Course> GetByIdAsync(int courseId);
        Task<IEnumerable<Course>> GetCoursesByTeacherAsync(int teacherId);
        Task AddAsync(Course course);
    }
}
