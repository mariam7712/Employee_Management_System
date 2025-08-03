using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management_System.DAL.Helpers;

namespace Employee_Management_System.DAL.Models
{
    public class Signature
    {
        public Guid SignatureId { get; set; }
        public Guid EmployeeId { get; set; }
        public SignatureType SignatureType { get; set; }
        public string SignaturePath { get; set; }
        public DateTime CreatedAt { get; set; }

        public Employee Employee { get; set; }
    }
}
