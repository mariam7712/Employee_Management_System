using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Employee_Management_System.DAL.Context;
using Employee_Management_System.DAL.Repositories.AttendanceRepo;
using Employee_Management_System.DAL.Repositories.DepartmentRepo;
using Employee_Management_System.DAL.Repositories.EmployeeRepo;
using Employee_Management_System.DAL.Repositories.SignatureRepo;
using Employee_Management_System.DAL.Repositories.UserRepo;


namespace Employee_Management_System.DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IDepartmentRepo Department { get; }
        public IAttendanceRepo Attendance { get; }
        public IUserRepo User { get; }
        public ISignatureRepo Signature { get; }
        public IEmployeeRepo Employee { get; }


        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            Attendance = new AttendanceRepo(context);
            Department = new DepartmentRepo(context);
            Employee = new EmployeeRepo(context);
            User = new UserRepo(context);
            Signature = new SignatureRepo(context);
        }

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}
