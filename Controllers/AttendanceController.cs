using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.ViewModels;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    [Authorize(Roles = "Admin,Teacher")]
    public class AttendanceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AttendanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Attendance List
        public IActionResult Index()
        {
            var attendanceList = _context.Attendance
                .Include(a => a.Student)
                .OrderByDescending(a => a.AttendanceDate)
                .ToList();

            return View(attendanceList);
        }

        // GET: Attendance/MarkAttendance
        [HttpGet]
        public IActionResult MarkAttendance()
        {
            var students = _context.Students.ToList();

            var model = new MarkAttendanceViewModel
            {
                AttendanceDate = DateTime.Today,
                Students = students
            };

            for (int i = 0; i < students.Count; i++)
            {
                model.AttendanceList.Add(new AttendanceEntryViewModel
                {
                    StudentId = students[i].StudentId,
                    Status = "Present"
                });
            }

            return View(model);
        }

        // POST: Attendance/MarkAttendance
        [HttpPost]
        public IActionResult MarkAttendance(MarkAttendanceViewModel model)
        {
            foreach (var item in model.AttendanceList)
            {
                var attendance = _context.Attendance
                    .FirstOrDefault(x =>
                        x.StudentId == item.StudentId &&
                        x.AttendanceDate.Date == model.AttendanceDate.Date);

                if (attendance == null)
                {
                    attendance = new Attendance
                    {
                        StudentId = item.StudentId,
                        AttendanceDate = model.AttendanceDate,
                        Status = item.Status
                    };

                    _context.Attendance.Add(attendance);
                }
                else
                {
                    attendance.Status = item.Status;

                    _context.Attendance.Update(attendance);
                }
            }

            _context.SaveChanges();

            TempData["Success"] =
                "Attendance saved successfully.";

            return RedirectToAction(nameof(Index));
        }
        public IActionResult ExportAttendanceExcel(string department, DateTime? attendanceDate)
        {
            var query = _context.Attendance
                .Include(a => a.Student)
                .AsQueryable();

            // Filter by Department
            if (!string.IsNullOrWhiteSpace(department))
            {
                query = query.Where(x =>
                    x.Student.Department == department);
            }

            // Filter by Attendance Date
            if (attendanceDate.HasValue)
            {
                query = query.Where(x =>
                    x.AttendanceDate.Date ==
                    attendanceDate.Value.Date);
            }

            var attendanceData = query
                .OrderByDescending(x => x.AttendanceDate)
                .ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet =
                    workbook.Worksheets.Add("Attendance");

                // Header
                worksheet.Cell(1, 1).Value = "Date";
                worksheet.Cell(1, 2).Value = "Student ID";
                worksheet.Cell(1, 3).Value = "Student Name";
                worksheet.Cell(1, 4).Value = "Department";
                worksheet.Cell(1, 5).Value = "Status";

                // Header Style
                var headerRange = worksheet.Range("A1:E1");

                headerRange.Style.Font.Bold = true;

                headerRange.Style.Fill.BackgroundColor =
                    XLColor.LightBlue;

                int row = 2;

                foreach (var item in attendanceData)
                {
                    worksheet.Cell(row, 1).Value =
                        item.AttendanceDate.ToString("dd-MM-yyyy");

                    worksheet.Cell(row, 2).Value =
                        item.Student.StudentId;

                    worksheet.Cell(row, 3).Value =
                        item.Student.FirstName + " " +
                        item.Student.LastName;

                    worksheet.Cell(row, 4).Value =
                        item.Student.Department;

                    worksheet.Cell(row, 5).Value =
                        item.Status;

                    row++;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);

                    var content = stream.ToArray();

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"AttendanceReport_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
                }
            }
        }

    }

}
