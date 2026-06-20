namespace HRInternalApp.Models
{
    // Represents an attendance record for an employee
    public class Attendance
    {
        // Primary key
        public int AttendanceId { get; set; }

        // Foreign key to the Employee
        public int EmployeeId { get; set; }

        // Navigation property for the related Employee
        public Employee Employee { get; set; }

        // The date of the attendance record
        public DateTime Date { get; set; }

        // True if the employee was present; false if absent.
        public bool IsPresent { get; set; }
    }
}