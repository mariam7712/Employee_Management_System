using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System.DTOs
{

    public class LoginResponseDto
    {
        public string UserId { get; set; }
        public string Token { get; set; }
        public DateTime TokenExpiration { get; set; }
        public string DeptRole { get; set; }

        public LoginResponseDto(string userId, string token, DateTime tokenExpiration, string role)
        {
            UserId = userId;
            Token = token;
            TokenExpiration = tokenExpiration;
            DeptRole = role;
        }
    }


}
