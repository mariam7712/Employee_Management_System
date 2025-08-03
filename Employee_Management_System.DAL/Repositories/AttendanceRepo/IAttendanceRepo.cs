using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management_System.DAL.Models;

namespace Employee_Management_System.DAL.Repositories.AttendanceRepo
{
    public interface IAttendanceRepo : IGenericRepository<Attendance>
    {
        public IQueryable<Attendance> GetAll();
        Task<Attendance> GetTodayCheckInAsync(Guid employeeId, DateTime today);
        Task<List<Attendance>> GetTodayAttendanceAsync(DateTime date, DateTime tomorrow);

    }
}
