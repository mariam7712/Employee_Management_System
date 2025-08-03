using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management_System.DAL.Repositories.AttendanceRepo;
using Employee_Management_System.DAL.Repositories.DepartmentRepo;
using Employee_Management_System.DAL.Repositories.EmployeeRepo;
using Employee_Management_System.DAL.Repositories.SignatureRepo;
using Employee_Management_System.DAL.Repositories.UserRepo;

namespace Employee_Management_System.DAL
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepo User { get; }
        ISignatureRepo Signature { get; }
        IEmployeeRepo Employee { get; }
        IAttendanceRepo Attendance { get; }

        IDepartmentRepo Department { get; }
        Task<int> CompleteAsync();
    }
}
