using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc; 
using Serilog.Core;
using StudentManagementSystem.Interfaces;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    [Authorize(Roles = "Admin")]
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;

        private readonly ILogger<StudentController> _logger;
        public StudentController(IStudentService studentService, ILogger<StudentController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        public IActionResult Index(string searchText)
        {
            _logger.LogInformation("Searching students with keyword: {SearchText}",searchText);

            var students =_studentService.SearchStudents(searchText);

            return View(students);
        }

        public IActionResult Create()
        {
            _logger.LogInformation("Opening Create Student page");

            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            _logger.LogInformation("Creating new student");

            if (_studentService.IsEmailExists(student.Email))
            {
                ModelState.AddModelError("Email","Email already exists.");

                _logger.LogWarning("Duplicate email detected: {Email}",student.Email);
            }


            if (ModelState.IsValid)
            {
                _studentService.CreateStudent(student);

                _logger.LogInformation("Student created successfully");

                return RedirectToAction("Index");
            }
            _logger.LogWarning("Student creation failed due to validation");

            return View(student);
        }

        public IActionResult Edit(int id)
        {
            _logger.LogInformation("Fetching student for edit. Id: {StudentId}",id);

            var student = _studentService.GetStudent(id);
            if (student == null)
            {
                _logger.LogWarning("Student not found for edit. Id: {StudentId}",id);

                return NotFound();
            }
            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(Student student)
        {
            _logger.LogInformation("Updating student. Id: {StudentId}",student.StudentId);

            if (ModelState.IsValid)
            {
                try
                {
                    _studentService.UpdateStudent(student);

                    _logger.LogInformation("Student updated successfully. Id: {StudentId}", student.StudentId);

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,"Error occurred while updating student. Id: {StudentId}",student.StudentId);

                    ModelState.AddModelError("","Unable to update student.");
                }
            }

            _logger.LogWarning("Student update failed due to validation.");

            return View(student);
        }
        public IActionResult Delete(int id)
        {
            _logger.LogInformation("Deleting student. Id: {StudentId}",id);

            _studentService.DeleteStudent(id);

            _logger.LogInformation("Student deleted successfully. Id: {StudentId}",id);

            return RedirectToAction("Index");
        }
    }
}