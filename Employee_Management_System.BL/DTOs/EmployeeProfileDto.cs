using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System.BL.DTOs
{
    public class EmployeeProfileDto
    {
        // Personal Info
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string NationalId { get; set; }
        public int Age { get; set; }
        public string DepartmentName { get; set; }

        // Weekly Attendance
        public List<AttendanceDto> WeeklyAttendance { get; set; }
    }

}
