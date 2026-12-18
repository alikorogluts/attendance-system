using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttendanceSystem.Business.IServices

{
    public interface IAccountService
    {
        Task<bool> LoginAsync(string email, string password);
        Task<string> GetUserRoleAsync(string email);
    }
}
