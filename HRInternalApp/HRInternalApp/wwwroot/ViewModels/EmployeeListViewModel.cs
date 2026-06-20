using HRInternalApp.Models;

namespace HRInternalApp.ViewModels
{
    // View model for the Employee List page including filters and pagination
    public class EmployeeListViewModel
    {
        // List of employees for the current page
        public IEnumerable<EmployeeViewModel> Employees { get; set; }

        // Pagination information
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        // Selected filter values
        public int? SelectedDepartmentId { get; set; }
        public int? SelectedEmployeeTypeId { get; set; }
        public bool? SelectedStatus { get; set; }

        // Dropdown lists for filter options
        public IEnumerable<Department> Departments { get; set; }
        public IEnumerable<EmployeeType> EmployeeTypes { get; set; }
    }
}