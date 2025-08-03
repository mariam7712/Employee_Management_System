using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management_System.DAL.Context;
using Employee_Management_System.DAL.Models;

namespace Employee_Management_System.DAL.Repositories.UserRepo
{
    public class UserRepo : GenericRepository<User>, IUserRepo
    {
        public UserRepo(AppDbContext context) : base(context)
        {
        }
    }
}
