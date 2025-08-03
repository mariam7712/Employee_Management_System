
using Employee_Management_System.DAL.Context;
using Employee_Management_System.DAL.Repositories.AttendanceRepo;
using Employee_Management_System.DAL.Repositories.DepartmentRepo;
using Employee_Management_System.DAL.Repositories.EmployeeRepo;
using Employee_Management_System.DAL.Repositories.SignatureRepo;
using Employee_Management_System.DAL.Repositories.UserRepo;
using Employee_Management_System.DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;



namespace Employee_Management_System.DAL;

public static class DataAccessExtensions
{
    public static void AddDataAccessServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");
        Console.WriteLine("CONN STRING: " + connectionString);
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IDepartmentRepo, DepartmentRepo>();
        services.AddScoped<IUserRepo, UserRepo>();
        services.AddScoped<IAttendanceRepo, AttendanceRepo>();
        services.AddScoped<IEmployeeRepo, EmployeeRepo>();
        services.AddScoped<ISignatureRepo, SignatureRepo>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
    }
}
