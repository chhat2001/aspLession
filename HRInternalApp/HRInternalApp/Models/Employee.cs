using System.ComponentModel.DataAnnotations.Schema;

namespace HRInternalApp.Models
{
    // Represents an employee with details and related navigation properties
    public class Employee
    {
        public int EmployeeId { get; set; }           // Primary Key
        public string FirstName { get; set; }         // First Name
        public string LastName { get; set; }          // Last Name
        public string Email { get; set; }             // Email address

        // Foreign Key and Navigation for Department
        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        // Foreign Key and Navigation for EmployeeType
        public int EmployeeTypeId { get; set; }
        public EmployeeType EmployeeType { get; set; }

        public DateTime JoinDate { get; set; }          // Date the employee joined
        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }             // Salary
        public bool IsActive { get; set; }              // Active status

        // Navigation property for Attendance records
        public ICollection<Attendance> Attendances { get; set; }
    }
}