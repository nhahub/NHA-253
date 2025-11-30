namespace EMS.ViewModels
{
    public class ReportsViewModel
    {
        public int TotalEmployees { get; set; }
        public int TotalDepartments { get; set; }
        public int TotalDesignations { get; set; }
        public decimal AverageSalary { get; set; }

        public int? SelectedDepartmentId { get; set; }
        public int? SelectedEmployeeTypeId { get; set; }

        public List<DepartmentDto> Departments { get; set; } = new();
        public List<EmployeeTypeDto> EmployeeTypes { get; set; } = new();

        public List<DepartmentReportDto> DepartmentReport { get; set; } = new();
        public List<GenderReportDto> GenderReport { get; set; } = new();
        public List<EmployeeTypeReportDto> EmployeeTypeReport { get; set; } = new();
        public List<RecentHireDto> RecentHires { get; set; } = new();
    }

    public class DepartmentReportDto
    {
        public string DepartmentName { get; set; }
        public int Count { get; set; }
    }

    public class GenderReportDto
    {
        public string Gender { get; set; }
        public int Count { get; set; }
    }

    public class EmployeeTypeReportDto
    {
        public string EmployeeTypeName { get; set; }
        public int Count { get; set; }
    }

    public class RecentHireDto
    {
        public string FullName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public DateTime HireDate { get; set; }
    }

    public class EmployeeTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}