using EMS.Data;
using EMS.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EMS.Controllers
{
    public class PerformanceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PerformanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var viewModel = new PerformanceViewModel
            {
                TotalEmployees = _context.Employees.Count(),
                TopPerformers = 15, 
                AverageAttendance = 95.5m, 
                AverageRating = 4.2m, 

                DepartmentPerformance = _context.Departments
                    .Select(d => new DepartmentPerformanceDto
                    {
                        DepartmentName = d.Name,
                        EmployeeCount = d.Employees.Count,
                        AverageRating = 4.0m, 
                        AttendanceRate = 95m 
                    })
                    .ToList(),


                TopPerformersList = _context.Employees
                    .Include(e => e.Department)
                    .Take(6)
                    .Select(e => new TopPerformerDto
                    {
                        EmployeeName = e.FullName,
                        Department = e.Department.Name,
                        Rating = 4.8m,
                        TasksCompleted = 25 
                    })
                    .ToList(),



                RecentActivities = _context.Employees
                    .Take(5)
                    .Select(e => new RecentActivityDto
                    {
                        EmployeeName = e.FullName,
                        Activity = "Completed monthly performance review",
                        Date = DateTime.Now.AddDays(-new Random().Next(1, 30)),
                        Rating = 4.5m
                    })
                    .ToList()
            };

            return View(viewModel);
        }
    }
}
