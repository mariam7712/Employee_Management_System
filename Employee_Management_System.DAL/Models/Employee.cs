using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System.DAL.Models
{
    public class Employee
    {
        public Guid EmployeeId { get; set; }
        public string UserId { get; set; }
        public int DepartmentId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string NationalId { get; set; }
        public int Age { get; set; }
        public DateTime HireDate { get; set; }
        public DateTime UpdatedAt { get; set; }

        public User User { get; set; }
        public Department Department { get; set; }
        public virtual ICollection<Attendance> Attendances { get; set; } = new HashSet<Attendance>();

        public virtual ICollection<Signature> Signatures { get; set; } = new HashSet<Signature>();

    }
}
