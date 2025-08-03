using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management_System.BL.DTOs;
using Employee_Management_System.DAL;
using Employee_Management_System.DAL.Models;

namespace Employee_Management_System.BL.AttendanceService
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IUnitOfWork _unitOfWork;
        public AttendanceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        //public async Task<string> DailyCheckInAsync(Guid employeeId)
        //{
        //    var now = DateTime.Now;

        //    var today = DateTime.Today;
        //    var startTime = today.AddHours(7).AddMinutes(30);
        //    var endTime = today.AddHours(9);

        //    if (now < startTime || now > endTime)
        //        return "Check-in is allowed between 7:30 AM and 9:00 AM only.";

        //    var existingCheckIn = await _unitOfWork.Attendance.GetTodayCheckInAsync(employeeId, today);

        //    if (existingCheckIn != null)
        //        return "You have already checked in today.";

        //    var attendance = new Attendance
        //    {
        //        EmployeeId = employeeId,
        //        CheckInTime = now
        //    };

        //    await _unitOfWork.Attendance.AddAsync(attendance);
        //    await _unitOfWork.CompleteAsync();

        //    return "Check-in successful.";
        //}

        public async Task<string> DailyCheckInAsync(Guid employeeId)
        {
            var employee = await _unitOfWork.Employee.GetByIdAsync(employeeId);
            if (employee == null)
                return "Employee not found.";

            var today = DateTime.Today;

            var attendance = await _unitOfWork.Attendance.GetTodayCheckInAsync(employeeId, today);

            if (attendance != null)
                return "You already checked in today.";

            var now = DateTime.Now;

            var startTime = DateTime.Today.AddHours(2);
            var endTime = DateTime.Today.AddDays(1).AddHours(7);

            if (now >= startTime && now <= endTime)
            {
                var newAttendance = new Attendance
                {
                    EmployeeId = employeeId,
                    CheckInTime = now,
                };

                await _unitOfWork.Attendance.AddAsync(newAttendance);
                await _unitOfWork.CompleteAsync();

                return "Check-in successful.";
            }

            return $"You can only check in between {startTime:hh\\:mm tt} and {endTime:hh\\:mm tt}.";
        }

        public async Task<List<AttendanceDto>> GetTodayAttendanceAsync()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var todayAttendance = await _unitOfWork.Attendance.GetTodayAttendanceAsync(today, tomorrow);

            var result = new List<AttendanceDto>();

            foreach (var attendance in todayAttendance)
            {
                var employee = await _unitOfWork.Employee.GetByIdAsync(attendance.EmployeeId);
                if (employee == null) continue;

                result.Add(new AttendanceDto
                {

                    EmployeeId = attendance.EmployeeId,
                    CheckInTime = attendance.CheckInTime,
                    CheckOutTime = attendance.CheckOutTime,
                    Employee = new EmployeeDto
                    {

                        FirstName = employee.FirstName,
                        LastName = employee.LastName
                    }
                });
            }

            return result;
        }


    }
}
