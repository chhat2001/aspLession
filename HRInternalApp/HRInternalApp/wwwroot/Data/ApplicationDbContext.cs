using HRInternalApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HRInternalApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Inject options via Dependency Injection
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        // Configure model and seed data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, Name = "HR" },
                new Department { DepartmentId = 2, Name = "Finance" },
                new Department { DepartmentId = 3, Name = "IT" }
            );

            // Seed Employee Types
            modelBuilder.Entity<EmployeeType>().HasData(
                new EmployeeType { EmployeeTypeId = 1, TypeName = "Full Time" },
                new EmployeeType { EmployeeTypeId = 2, TypeName = "Part Time" },
                new EmployeeType { EmployeeTypeId = 3, TypeName = "Contractor" }
            );

            // Seed Employees (10 employees, each on a single row)
            modelBuilder.Entity<Employee>().HasData(
                new Employee { EmployeeId = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", DepartmentId = 1, EmployeeTypeId = 1, JoinDate = new DateTime(2020, 1, 15), Salary = 60000, IsActive = true },
                new Employee { EmployeeId = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com", DepartmentId = 2, EmployeeTypeId = 2, JoinDate = new DateTime(2021, 3, 1), Salary = 40000, IsActive = true },
                new Employee { EmployeeId = 3, FirstName = "Bob", LastName = "Johnson", Email = "bob.johnson@example.com", DepartmentId = 3, EmployeeTypeId = 3, JoinDate = new DateTime(2022, 7, 10), Salary = 50000, IsActive = false },
                new Employee { EmployeeId = 4, FirstName = "Alice", LastName = "Williams", Email = "alice.williams@example.com", DepartmentId = 1, EmployeeTypeId = 1, JoinDate = new DateTime(2019, 5, 20), Salary = 65000, IsActive = true },
                new Employee { EmployeeId = 5, FirstName = "Michael", LastName = "Brown", Email = "michael.brown@example.com", DepartmentId = 2, EmployeeTypeId = 2, JoinDate = new DateTime(2018, 8, 15), Salary = 55000, IsActive = true },
                new Employee { EmployeeId = 6, FirstName = "Linda", LastName = "Davis", Email = "linda.davis@example.com", DepartmentId = 3, EmployeeTypeId = 3, JoinDate = new DateTime(2023, 2, 1), Salary = 48000, IsActive = false },
                new Employee { EmployeeId = 7, FirstName = "David", LastName = "Miller", Email = "david.miller@example.com", DepartmentId = 1, EmployeeTypeId = 1, JoinDate = new DateTime(2020, 9, 10), Salary = 62000, IsActive = true },
                new Employee { EmployeeId = 8, FirstName = "Susan", LastName = "Wilson", Email = "susan.wilson@example.com", DepartmentId = 2, EmployeeTypeId = 2, JoinDate = new DateTime(2021, 1, 5), Salary = 43000, IsActive = true },
                new Employee { EmployeeId = 9, FirstName = "Robert", LastName = "Moore", Email = "robert.moore@example.com", DepartmentId = 3, EmployeeTypeId = 3, JoinDate = new DateTime(2022, 11, 1), Salary = 51000, IsActive = false },
                new Employee { EmployeeId = 10, FirstName = "Karen", LastName = "Taylor", Email = "karen.taylor@example.com", DepartmentId = 1, EmployeeTypeId = 1, JoinDate = new DateTime(2019, 12, 12), Salary = 70000, IsActive = true }
            );

            // Seed Attendance records (2 per employee, each on a single row)
            modelBuilder.Entity<Attendance>().HasData(
                new Attendance { AttendanceId = 1, EmployeeId = 1, Date = DateTime.Today.AddDays(-1), IsPresent = true },
                new Attendance { AttendanceId = 2, EmployeeId = 1, Date = DateTime.Today, IsPresent = true },
                new Attendance { AttendanceId = 3, EmployeeId = 2, Date = DateTime.Today.AddDays(-1), IsPresent = true },
                new Attendance { AttendanceId = 4, EmployeeId = 2, Date = DateTime.Today, IsPresent = false },
                new Attendance { AttendanceId = 5, EmployeeId = 3, Date = DateTime.Today.AddDays(-1), IsPresent = false },
                new Attendance { AttendanceId = 6, EmployeeId = 3, Date = DateTime.Today, IsPresent = true },
                new Attendance { AttendanceId = 7, EmployeeId = 4, Date = DateTime.Today.AddDays(-1), IsPresent = true },
                new Attendance { AttendanceId = 8, EmployeeId = 4, Date = DateTime.Today, IsPresent = true },
                new Attendance { AttendanceId = 9, EmployeeId = 5, Date = DateTime.Today.AddDays(-1), IsPresent = true },
                new Attendance { AttendanceId = 10, EmployeeId = 5, Date = DateTime.Today, IsPresent = false },
                new Attendance { AttendanceId = 11, EmployeeId = 6, Date = DateTime.Today.AddDays(-1), IsPresent = false },
                new Attendance { AttendanceId = 12, EmployeeId = 6, Date = DateTime.Today, IsPresent = true },
                new Attendance { AttendanceId = 13, EmployeeId = 7, Date = DateTime.Today.AddDays(-1), IsPresent = true },
                new Attendance { AttendanceId = 14, EmployeeId = 7, Date = DateTime.Today, IsPresent = true },
                new Attendance { AttendanceId = 15, EmployeeId = 8, Date = DateTime.Today.AddDays(-1), IsPresent = true },
                new Attendance { AttendanceId = 16, EmployeeId = 8, Date = DateTime.Today, IsPresent = false },
                new Attendance { AttendanceId = 17, EmployeeId = 9, Date = DateTime.Today.AddDays(-1), IsPresent = false },
                new Attendance { AttendanceId = 18, EmployeeId = 9, Date = DateTime.Today, IsPresent = true },
                new Attendance { AttendanceId = 19, EmployeeId = 10, Date = DateTime.Today.AddDays(-1), IsPresent = true },
                new Attendance { AttendanceId = 20, EmployeeId = 10, Date = DateTime.Today, IsPresent = true }
            );
        }

        // DbSets for each entity/table
        public DbSet<Department> Departments { get; set; }
        public DbSet<EmployeeType> EmployeeTypes { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
    }
}