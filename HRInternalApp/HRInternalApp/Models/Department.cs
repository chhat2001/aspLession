namespace HRInternalApp.Models
{
    // Represents a Department (e.g., HR, IT, Finance)
    public class Department
    {
        public int DepartmentId { get; set; }         // Primary Key
        public string Name { get; set; }              // Department Name

        // Navigation property to related Employees
        public ICollection<Employee> Employees { get; set; }
    }
}