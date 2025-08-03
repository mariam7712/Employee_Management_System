using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management_System.DAL.Helpers;

namespace Employee_Management_System.BL.DTOs
{
    public class SignatureDto
    {
        public string SignaturePath { get; set; }
        public SignatureType SignatureType { get; set; }
    }
}
