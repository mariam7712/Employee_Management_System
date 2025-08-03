
using Employee_Management_System.BL.DTOs;
using Employee_Management_System.BL.DTOs.User;
using Employee_Management_System.BL.EmployeeService;
using Employee_Management_System.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;

using Employee_Management_System.DTOs;

using Employee_Management_System.DAL.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Employee_Management_System.DAL.Helpers;

namespace Employee_Management_System.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly EmployeeService _employeeService;
        private readonly Guid e74f9c1b3a724d4da9a3ff4b6f1ec7c3;

        public UserController(
            IConfiguration configuration,
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager,
            IUnitOfWork unitOfWork,
            EmployeeService employeeService)
        {
            _configuration = configuration;
            _userManager = userManager;
            _roleManager = roleManager;
            _unitOfWork = unitOfWork;
            _employeeService = employeeService;
        }

        [HttpPost("login")]
        public async Task<Results<Ok<LoginResponseDto>, UnauthorizedHttpResult>> Login(LoginCredentials credentials)
        {
            var user = await _userManager.FindByNameAsync(credentials.UserName);
            if (user == null)
                return TypedResults.Unauthorized();

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, credentials.Password);
            if (!isPasswordValid)
                return TypedResults.Unauthorized();

            var claims = await _userManager.GetClaimsAsync(user);
            var tokenDto = GenerateTokenAsync(claims.ToList());

            var role = claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value ?? "Employee";

            var response = new LoginResponseDto(user.Id, tokenDto.Token, tokenDto.TokenExpiration, role);
            return TypedResults.Ok(response);
        }

        [HttpPost("register")]
        public async Task<Results<NoContent, BadRequest<List<string>>>> Register(RegisterDto registerDto)
        {
            var user = new User
            {
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                DeptRole = !string.IsNullOrEmpty(registerDto.DeptRole)
        ? Enum.Parse<UserRole>(registerDto.DeptRole, ignoreCase: true)
        : UserRole.Employee
            };

            var creationResult = await _userManager.CreateAsync(user, registerDto.Password);
            if (!creationResult.Succeeded)
            {
                var errors = creationResult.Errors.Select(e => e.Description).ToList();
                return TypedResults.BadRequest(errors);
            }

            if (!string.IsNullOrEmpty(registerDto.DeptRole))
            {
                var roleExists = await _roleManager.RoleExistsAsync(registerDto.DeptRole);
                if (!roleExists)
                {
                    return TypedResults.BadRequest(new List<string> { $"Role '{registerDto.DeptRole}' does not exist." });
                }

                await _userManager.AddToRoleAsync(user, registerDto.DeptRole);
                await _userManager.AddClaimAsync(user, new Claim(ClaimTypes.Role, registerDto.DeptRole));
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email)
            };

            await _userManager.AddClaimsAsync(user, claims);

            if (registerDto.DeptRole?.ToLower() == "employee")
            {
                var employeeDto = new EmployeeDto
                {
                    FirstName = "DefaultFirst",
                    LastName = "DefaultLast",
                    PhoneNumber = "0000000000",
                    NationalId = "00000000000000",
                    Age = 25,
                    UserId = user.Id,
                    DepartmentId = 1
,
                    Signature = new List<SignatureDto>()
                };


                await _employeeService.AddEmployeeAsync(employeeDto);
            }

            await _unitOfWork.CompleteAsync();
            return TypedResults.NoContent();
        }

        private TokenDto GenerateTokenAsync(List<Claim> claims)
        {
            var secretKey = _configuration.GetValue<string>("secretKey");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var token = new JwtSecurityToken(
                expires: DateTime.Now.AddHours(1),
                claims: claims,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return new TokenDto(tokenString, token.ValidTo);
        }
    }
}
