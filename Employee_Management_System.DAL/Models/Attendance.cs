using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System.DAL.Models
{
    public class Attendance
    {
        public readonly DateTime Date;

        public Guid AttendanceId { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public Employee Employee { get; set; }
    }
}
