namespace EMS.ViewModels
{
    public class DepartmentListViewModel
    {
        public List<DepartmentDto> Departments { get; set; } = new();
    }

    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int EmployeeCount { get; set; }
        public int DesignationCount { get; set; }
        public List<string> Designations { get; set; } = new();
    }
}
