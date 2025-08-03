using Employee_Management_System.BL.DTOs;
using Employee_Management_System.BL.EmployeeService;
using Employee_Management_System.DAL.Models;
using Employee_Management_System.DAL;
using Employee_Management_System.DAL.Helpers;
using Org.BouncyCastle.Crypto.Generators;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;

public class EmployeeService : IEmployeeService
{
    private readonly IUnitOfWork _unitOfWork;

    public EmployeeService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task AddEmployeeAsync(EmployeeDto dto)
    {
        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber,
            NationalId = dto.NationalId,
            Age = dto.Age,
            UserId = dto.UserId,
            DepartmentId = dto.DepartmentId,
            HireDate = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Signatures = dto.Signature?.Select(s => new Signature
            {
                CreatedAt = DateTime.UtcNow,
                SignaturePath = s.SignaturePath,
                SignatureType = s.SignatureType,

            })
            .ToList()
        };

        await _unitOfWork.Employee.AddAsync(employee);
        await _unitOfWork.CompleteAsync();
    }


    public async Task UpdateEmployeeAsync(Guid id, EmployeeDto dto)
    {
        var employee = await _unitOfWork.Employee.GetByIdAsync(id);
        if (employee == null)
        {
            throw new Exception("Employee not found");
        }

        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.PhoneNumber = dto.PhoneNumber;
        employee.NationalId = dto.NationalId;
        employee.Age = dto.Age;
        employee.Signatures = dto.Signature?.Select(s => new Signature
        {
            CreatedAt = DateTime.UtcNow,
            SignaturePath = s.SignaturePath,
            SignatureType = s.SignatureType,

        })
            .ToList();
        employee.DepartmentId = dto.DepartmentId;

        _unitOfWork.Employee.Update(employee);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteEmployeeAsync(Guid id)
    {
        var employee = await _unitOfWork.Employee.GetByIdAsync(id);
        if (employee == null)
        {
            throw new Exception("Employee not found");
        }

        _unitOfWork.Employee.Delete(employee);
        await _unitOfWork.CompleteAsync();
    }

    public async Task<List<EmployeeDto>> GetAllEmployeeAsync()
    {
        var employees = await _unitOfWork.Employee.GetAllAsync();
        if (employees == null || !employees.Any())
        {
            return new List<EmployeeDto>();
        }

        return employees.Select(e => new EmployeeDto
        {
            Id = e.EmployeeId,
            FirstName = e.FirstName,
            LastName = e.LastName,
            PhoneNumber = e.PhoneNumber,
            NationalId = e.NationalId,
            Age = e.Age,
            UserId = e.UserId,
            DepartmentId = e.DepartmentId,
            Signature = e.Signatures?.Select(s => new SignatureDto
            {
                SignaturePath = s.SignaturePath,
                SignatureType = s.SignatureType
            }).ToList()
        }).ToList();
    }


    public async Task<EmployeeDto> GetEmployeeByIdAsync(Guid id)
    {
        var employee = await _unitOfWork.Employee.GetByIdAsync(id);
        if (employee == null)
        {
            throw new Exception("Employee not found");
        }

        var employeeDto = new EmployeeDto
        {
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            PhoneNumber = employee.PhoneNumber,
            NationalId = employee.NationalId,
            Age = employee.Age,
            UserId = employee.UserId,
            DepartmentId = employee.DepartmentId,
            Signature = employee.Signatures?.Select(s => new SignatureDto
            {
                SignaturePath = s.SignaturePath,
                SignatureType = s.SignatureType
            }).ToList()
        };

        return employeeDto;
    }

    public async Task AddEmployeeAsyncByAdmin(EmployeeDto dto)
    {
        // 1. Create user
        var user = new User
        {
            UserName = dto.PhoneNumber,
            Email = $"{dto.PhoneNumber}@gmail.com",
            PhoneNumber = dto.PhoneNumber
        };

        // Hash the password
        var passwordHasher = new PasswordHasher<User>();
        user.PasswordHash = passwordHasher.HashPassword(user, "DefaultPassword123!");

        // Add user to DB first
        await _unitOfWork.User.AddAsync(user);
        await _unitOfWork.CompleteAsync();


        var employee = new Employee
        {
            UserId = user.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber,
            NationalId = dto.NationalId,
            Age = dto.Age,
            DepartmentId = dto.DepartmentId,
            HireDate = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Signatures = dto.Signature?.Select(s => new Signature
            {
                CreatedAt = DateTime.UtcNow,
                SignaturePath = s.SignaturePath,
                SignatureType = s.SignatureType
            }).ToList()
        };

        await _unitOfWork.Employee.AddAsync(employee);
        await _unitOfWork.CompleteAsync();
    }
    public async Task<EmployeeProfileDto> GetEmployeeProfile(Guid id)
    {
        var employee = await _unitOfWork.Employee.GetByIdAsync(id);

        if (employee == null)
            return null;

        // 🗓 Get Sunday of the current week
        var today = DateTime.Today;
        int daysSinceSunday = (int)today.DayOfWeek; // Sunday = 0, Monday = 1, ..., Saturday = 6
        var weekStart = today.AddDays(-daysSinceSunday); // Go back to Sunday

        // 📆 Get the date range: Sunday to Thursday (5 days)
        var weekEnd = weekStart.AddDays(5); // Not inclusive

        // 🕑 Define total time window: from Sunday 2 AM to Friday 6 AM
        var attendanceStart = weekStart.AddHours(2);
        var attendanceEnd = weekStart.AddDays(5).AddHours(6); // Friday 6 AM

        // ✅ Fetch attendance in the entire week time window
        var attendances = await _unitOfWork.Attendance.GetAll()
            .Where(a => a.EmployeeId == employee.EmployeeId &&
                        a.CheckInTime >= attendanceStart &&
                        a.CheckInTime < attendanceEnd)
            .ToListAsync();

        var weeklyAttendance = new List<AttendanceDto>();
        int totalCheckIns = 0;

        for (int i = 0; i < 5; i++) // Sunday to Thursday
        {
            var day = weekStart.AddDays(i);
            var startTime = day.AddHours(2);    // 2:00 AM
            var endTime = day.AddHours(7);      // 7:00 AM (same day)

            // Find first check-in in 2AM–6AM window for the day
            var checkIn = attendances
                .FirstOrDefault(a => a.CheckInTime >= startTime && a.CheckInTime < endTime);

            if (checkIn != null)
                totalCheckIns++;

            weeklyAttendance.Add(new AttendanceDto
            {
                CheckInTime = checkIn?.CheckInTime ?? DateTime.MinValue
            });
        }

        return new EmployeeProfileDto
        {
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            PhoneNumber = employee.PhoneNumber,
            NationalId = employee.NationalId,
            Age = employee.Age,
            DepartmentName = employee.Department?.Name,
            WeeklyAttendance = weeklyAttendance,
            // TotalWeeklyCheckIns = totalCheckIns
        };
    }

}




//public async Task<List<EmployeeDto>> GetAllEmployeeAsync()
//{
//    var employees = await _context.Employees
//        .Include(e => e.Department)
//        .Include(e => e.Signatures)
//        .ToListAsync();

//    if (employees == null || !employees.Any())
//    {
//        return new List<EmployeeDto>();
//    }

//    return employees.Select(e => new EmployeeDto
//    {
//        Id = e.EmployeeId,
//        FirstName = e.FirstName,
//        LastName = e.LastName,
//        PhoneNumber = e.PhoneNumber,
//        NationalId = e.NationalId,
//        Age = e.Age,
//        UserId = e.UserId,
//        DepartmentId = e.DepartmentId,
//        DepartmentName = e.Department?.Name,
//        Signature = e.Signatures?.Select(s => new SignatureDto
//        {
//            SignaturePath = s.SignaturePath,
//            SignatureType = s.SignatureType
//        }).ToList()
//    }).ToList();
//}