using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management_System.DAL.Context;
using Employee_Management_System.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.DAL.Repositories.AttendanceRepo
{
    public class AttendanceRepo : GenericRepository<Attendance>, IAttendanceRepo
    {
        public AttendanceRepo(AppDbContext context) : base(context)
        {
        }

        public IQueryable<Attendance> GetAll()
        {
            return _context.Attendances.AsQueryable();
        }

        public async Task<List<Attendance>> GetTodayAttendanceAsync(DateTime date, DateTime tomorrow)
        {
            tomorrow = date.Date.AddDays(1);

            return await _context.Attendances
                .Where(a => a.CheckInTime >= date.Date && a.CheckInTime < tomorrow)
                .Include(a => a.Employee)
                .ToListAsync();
        }



        public async Task<Attendance> GetTodayCheckInAsync(Guid employeeId, DateTime date)
        {
            return await _context.Attendances
                .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.CheckInTime.Date == date.Date);
        }


    }
}
