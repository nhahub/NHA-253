using EMS.Data;
using EMS.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EMS.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? departmentId, int? employeeTypeId)
        {
            var query = _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .Include(e => e.EmployeeType)
                .AsQueryable();

            // Apply filters
            if (departmentId.HasValue && departmentId.Value > 0)
            {
                query = query.Where(e => e.DepartmentId == departmentId.Value);
            }

            if (employeeTypeId.HasValue && employeeTypeId.Value > 0)
            {
                query = query.Where(e => e.EmployeeTypeId == employeeTypeId.Value);
            }

            var employees = await query.ToListAsync();

            // Department Report
            var departmentReport = employees
                .GroupBy(e => e.Department?.Name ?? "Unassigned")
                .Select(g => new DepartmentReportDto
                {
                    DepartmentName = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToList();

            // Gender Report
            var genderReport = employees
                .GroupBy(e => e.Gender)
                .Select(g => new GenderReportDto
                {
                    Gender = g.Key,
                    Count = g.Count()
                })
                .ToList();

            // Employee Type Report
            var employeeTypeReport = employees
                .GroupBy(e => e.EmployeeType?.Name ?? "Unassigned")
                .Select(g => new EmployeeTypeReportDto
                {
                    EmployeeTypeName = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToList();

            // Recent Hires (Last 30 days)
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);
            var recentHires = employees
                .Where(e => e.HireDate >= thirtyDaysAgo)
                .OrderByDescending(e => e.HireDate)
                .Select(e => new RecentHireDto
                {
                    FullName = e.FullName,
                    Department = e.Department?.Name ?? "N/A",
                    Designation = e.Designation?.Name ?? "N/A",
                    HireDate = e.HireDate
                })
                .ToList();

            var viewModel = new ReportsViewModel
            {
                TotalEmployees = employees.Count,
                TotalDepartments = await _context.Departments.CountAsync(),
                TotalDesignations = await _context.Designations.CountAsync(),
                AverageSalary = employees.Any() ? employees.Average(e => e.Salary) : 0,

                SelectedDepartmentId = departmentId,
                SelectedEmployeeTypeId = employeeTypeId,

                Departments = await _context.Departments
                    .Select(d => new DepartmentDto { Id = d.Id, Name = d.Name })
                    .ToListAsync(),

                EmployeeTypes = await _context.EmployeeTypes
                    .Select(et => new EmployeeTypeDto { Id = et.Id, Name = et.Name })
                    .ToListAsync(),

                DepartmentReport = departmentReport,
                GenderReport = genderReport,
                EmployeeTypeReport = employeeTypeReport,
                RecentHires = recentHires
            };

            return View(viewModel);
        }
    }
}
