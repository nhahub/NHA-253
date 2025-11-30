namespace EMS.ViewModels
{
    public class PerformanceViewModel
    {
        public int TotalEmployees { get; set; }
        public int TopPerformers { get; set; }
        public decimal AverageAttendance { get; set; }
        public decimal AverageRating { get; set; }

        public List<DepartmentPerformanceDto> DepartmentPerformance { get; set; } = new();
        public List<TopPerformerDto> TopPerformersList { get; set; } = new();
        public List<RecentActivityDto> RecentActivities { get; set; } = new();
    }

    public class DepartmentPerformanceDto
    {
        public string DepartmentName { get; set; }
        public int EmployeeCount { get; set; }
        public decimal AverageRating { get; set; }
        public decimal AttendanceRate { get; set; }
    }

    public class TopPerformerDto
    {
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public decimal Rating { get; set; }
        public int TasksCompleted { get; set; }
    }


    public class RecentActivityDto
    {
        public string EmployeeName { get; set; }
        public string Activity { get; set; }
        public DateTime Date { get; set; }
        public decimal Rating { get; set; }
    }
}