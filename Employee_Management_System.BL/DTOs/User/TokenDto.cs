namespace Employee_Management_System.BL.DTOs.User
{
    public record TokenDto(string Token, DateTime Expiry)
    {
        public readonly DateTime TokenExpiration;
    }
}
