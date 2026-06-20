namespace HRInternalApp.Models
{
    // Represents the type of employee (e.g., Full Time, Part Time, Contractor)
    public class EmployeeType
    {
        public int EmployeeTypeId { get; set; }       // Primary Key
        public string TypeName { get; set; }          // Name of the type

        // Navigation property to related Employees
        public ICollection<Employee> Employees { get; set; }
    }
}