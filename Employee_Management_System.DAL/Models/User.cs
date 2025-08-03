using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNetCore.Identity;
using Employee_Management_System.DAL.Helpers;
using IdentityUser = Microsoft.AspNetCore.Identity.IdentityUser;

namespace Employee_Management_System.DAL.Models
{
    public class User : IdentityUser
    {
        public UserRole DeptRole { get; set; }
        public DateTime CreatedAt { get; set; }
        public Employee Employee { get; set; }
    }
}
