using EMS.Data;
using EMS.Models;
using EMS.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EMS.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Department
        public async Task<IActionResult> Index()
        {
            var departments = await _context.Departments
                .Include(d => d.Employees)
                .Include(d => d.Designations)
                .Select(d => new DepartmentDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    EmployeeCount = d.Employees.Count,
                    DesignationCount = d.Designations.Count,
                    Designations = d.Designations.Select(desig => desig.Name).ToList()
                })
                .ToListAsync();

            var viewModel = new DepartmentListViewModel
            {
                Departments = departments
            };

            return View(viewModel);
        }

        // POST: Create Department with Designations
        [HttpPost]
        public async Task<IActionResult> Create(string Name, List<string> Designations)
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                TempData["ErrorMessage"] = "Department name is required.";
                return RedirectToAction("Index");
            }

            var department = new Department
            {
                Name = Name
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            // Add designations if provided
            if (Designations != null && Designations.Any())
            {
                foreach (var desigName in Designations.Where(d => !string.IsNullOrWhiteSpace(d)))
                {
                    var designation = new Designation
                    {
                        Name = desigName.Trim(),
                        DepartmentId = department.Id
                    };
                    _context.Designations.Add(designation);
                }
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = $"Department '{Name}' created successfully with {Designations?.Count(d => !string.IsNullOrWhiteSpace(d)) ?? 0} designation(s)!";
            return RedirectToAction("Index");
        }

        // POST: Update Department with Designations
        [HttpPost]
        public async Task<IActionResult> Update(int Id, string Name, List<string> Designations)
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                TempData["ErrorMessage"] = "Department name is required.";
                return RedirectToAction("Index");
            }

            var department = await _context.Departments
                .Include(d => d.Designations)
                .FirstOrDefaultAsync(d => d.Id == Id);

            if (department == null)
            {
                TempData["ErrorMessage"] = "Department not found.";
                return RedirectToAction("Index");
            }

            department.Name = Name;

            // Remove old designations that are not in use by employees
            var oldDesignations = department.Designations.ToList();
            foreach (var oldDesig in oldDesignations)
            {
                var hasEmployees = await _context.Employees.AnyAsync(e => e.DesignationId == oldDesig.Id);
                if (!hasEmployees)
                {
                    _context.Designations.Remove(oldDesig);
                }
            }

            // Add new designations
            if (Designations != null && Designations.Any())
            {
                var existingDesigNames = department.Designations.Select(d => d.Name).ToList();
                foreach (var desigName in Designations.Where(d => !string.IsNullOrWhiteSpace(d)))
                {
                    var trimmedName = desigName.Trim();
                    if (!existingDesigNames.Contains(trimmedName))
                    {
                        var designation = new Designation
                        {
                            Name = trimmedName,
                            DepartmentId = department.Id
                        };
                        _context.Designations.Add(designation);
                    }
                }
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Department updated successfully!";
            return RedirectToAction("Index");
        }

        // POST: Delete Department
        [HttpPost]
        public async Task<IActionResult> Delete(int Id)
        {
            var department = await _context.Departments
                .Include(d => d.Employees)
                .Include(d => d.Designations)
                .FirstOrDefaultAsync(d => d.Id == Id);

            if (department == null)
            {
                TempData["ErrorMessage"] = "Department not found.";
                return RedirectToAction("Index");
            }

            if (department.Employees.Any())
            {
                TempData["ErrorMessage"] = $"Cannot delete '{department.Name}' because it has {department.Employees.Count} employee(s). Please reassign or remove employees first.";
                return RedirectToAction("Index");
            }

            // Delete associated designations first
            _context.Designations.RemoveRange(department.Designations);
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Department '{department.Name}' and its designations deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}