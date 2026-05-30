using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Data;
using System.Text.Json;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            /* DASHBOARD CARDS */

            ViewBag.TotalStudents =
                _context.Students.Count();

            ViewBag.TotalDepartments =
                _context.Students
                    .Select(x => x.Department)
                    .Distinct()
                    .Count();

            ViewBag.TotalUsers =
                _context.Users.Count();

            ViewBag.Attendance =
                "92%";

            /* DEPARTMENT CHART */

            var departmentData = _context.Students
                .GroupBy(x => x.Department)
                .Select(x => new
                {
                    Department = x.Key,
                    Count = x.Count()
                })
                .ToList();

            ViewBag.DepartmentLabels =
                JsonSerializer.Serialize(
                    departmentData.Select(x => x.Department));

            ViewBag.DepartmentCounts =
                JsonSerializer.Serialize(
                    departmentData.Select(x => x.Count));

            /* RECENT STUDENTS */

            ViewBag.RecentStudents = _context.Students
                .OrderByDescending(x => x.StudentId)
                .Take(5)
                .ToList();

            return View();
        }
    }
}