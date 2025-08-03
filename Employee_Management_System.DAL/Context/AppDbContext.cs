using Employee_Management_System.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.DAL.Context
{
    public class AppDbContext : IdentityDbContext<User, IdentityRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Define your tables
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Attendance> Attendances => Set<Attendance>();
        public DbSet<Signature> Signatures => Set<Signature>();
        public DbSet<User> AppUsers => Set<User>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Department>().HasData(
            new Department
            {
                DepartmentId = 1,
                Name = "HR",
                Description = "Human Resources Department",
            }
   );

            // Change default table name for Identity User
            builder.Entity<User>(e =>
            {
                e.ToTable("Users");
            });

            // Enum conversion if needed
            builder.Entity<User>()
                .Property(u => u.DeptRole)
                .HasConversion<string>();

            builder.Entity<Signature>()
                .Property(s => s.SignatureType)
                .HasConversion<string>();

            builder.Entity<Employee>()
            .HasOne(e => e.User)
            .WithOne(u => u.Employee)
            .HasForeignKey<Employee>(e => e.UserId);
        }
    }
}