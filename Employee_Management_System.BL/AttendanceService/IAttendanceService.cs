using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management_System.BL.DTOs;

namespace Employee_Management_System.BL.AttendanceService
{
    public interface IAttendanceService
    {
        Task<string> DailyCheckInAsync(Guid employeeId);
        Task<List<AttendanceDto>> GetTodayAttendanceAsync();


    }
}
