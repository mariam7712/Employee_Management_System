namespace Employee_Management_System.BL.DTOs.User
{
    public class RegisterDto
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string DeptRole { get; set; }  // "Admin" or "Employee"
    }

}
