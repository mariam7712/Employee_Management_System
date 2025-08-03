using Employee_Management_System.BL.AttendanceService;
using Employee_Management_System.BL.EmployeeService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System.Controllers.Employee
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly IAttendanceService _attendanceService;

        public EmployeeController(IEmployeeService employeeService, IAttendanceService attendanceService)
        {
            _employeeService = employeeService;
            _attendanceService = attendanceService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeProfile(Guid id)
        {
            var employeeProfile = await _employeeService.GetEmployeeProfile(id);

            if (employeeProfile == null)
                return NotFound();

            return Ok(employeeProfile);
        }
        [HttpPost("checkin/{employeeId}")]
        public async Task<IActionResult> DailyCheckIn(Guid employeeId)
        {
            var result = await _attendanceService.DailyCheckInAsync(employeeId);

            if (result == "Check-in successful.")
                return Ok(result);

            return BadRequest(result);
        }

    }

}
