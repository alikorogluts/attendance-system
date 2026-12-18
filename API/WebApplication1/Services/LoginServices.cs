using WepApi.Entities;
using WepApi.Context;
using WepApi.Dto.AccountDtos;

namespace WepApi.Services
{
    public record Account(string Email, string Name, string Role, int Id);

    public class LoginServices
    {
        private readonly ApplicationDbContext _context;

        public LoginServices(
            ApplicationDbContext context
            )
        {
            _context = context;
        }

        public Account? LoginCheck(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return null;

            var student = _context.Students.FirstOrDefault(s => s.Email == email);
            if (student != null && AccountPassword.Verify(email, student.Password, password, out var studentHash))
            {
                if (studentHash != null)
                {
                    student.Password = studentHash;
                    _context.SaveChanges();
                }
                return new(student.Email, student.FullName, "Student", student.StudentId);
            }

            var teacher = _context.Teachers.FirstOrDefault(t => t.Email == email);
            if (teacher != null && AccountPassword.Verify(email, teacher.Password, password, out var teacherHash))
            {
                if (teacherHash != null)
                {
                    teacher.Password = teacherHash;
                    _context.SaveChanges();
                }
                return new(teacher.Email, teacher.FullName, "Teacher", teacher.TeacherId);
            }

            return null;
        }

        public string RegisterUser(RegisterRequestDto data)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(data.email) || string.IsNullOrWhiteSpace(data.password))
                    return "E-posta ve parola zorunludur.";
                if (!IsEmailAvailable(data.email))
                {
                    return "Bu e-posta zaten kayıtlı";
                }

                if (data.email.EndsWith("@ogrenci.artvin.edu.tr"))
                {
                    // E-posta adresinde "@" öncesi öğrenci numarası olmalıdır.
                    var prefix = data.email.Split('@')[0];
                    if (!int.TryParse(prefix, out int studentNumber))
                    {
                        return "Geçersiz öğrenci numarası formatı";
                    }
                    var student = new Student
                    {
                        StudentId = studentNumber,
                        Email = data.email,
                        Password = AccountPassword.Hash(data.email, data.password),
                        FullName = data.fullName
                    };

                    _context.Students.Add(student);
                }
                else if (data.email.EndsWith("@artvin.edu.tr"))
                {
                    var teacher = new Teacher
                    {
                        Email = data.email,
                        Password = AccountPassword.Hash(data.email, data.password),
                        FullName = data.fullName
                    };
                    _context.Teachers.Add(teacher);
                }
                else
                {
                    return "Geçersiz e-posta formatı";
                }

                _context.SaveChanges();
                return "Kayıt başarıyla tamamlandı";
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                return "Kayıt yapılamadı.";
            }
        }

        public bool ResetPassword(string email, string password)
        {
            var student = _context.Students.SingleOrDefault(s => s.Email == email);
            var teacher = _context.Teachers.SingleOrDefault(t => t.Email == email);
            if ((student == null) == (teacher == null)) return false;
            var hash = AccountPassword.Hash(email, password);
            if (student != null) student.Password = hash;
            if (teacher != null) teacher.Password = hash;
            _context.SaveChanges();
            return true;
        }

        public bool IsEmailAvailable(string email)
        {
            return !_context.Students.Any(s => s.Email == email) && !_context.Teachers.Any(t => t.Email == email);
        }
    }
}
