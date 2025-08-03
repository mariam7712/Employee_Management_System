using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management_System.BL.DTOs;

namespace Employee_Management_System.BL.EmployeeService
{
    public interface IEmployeeService
    {
        Task AddEmployeeAsync(EmployeeDto employeeDto);
        Task AddEmployeeAsyncByAdmin(EmployeeDto employeeDto);
        Task UpdateEmployeeAsync(Guid id, EmployeeDto employeeDto);

        Task<List<EmployeeDto>> GetAllEmployeeAsync();


        Task<EmployeeProfileDto> GetEmployeeProfile(Guid id);
        Task<EmployeeDto> GetEmployeeByIdAsync(Guid id);

        Task DeleteEmployeeAsync(Guid id);
    }
}
