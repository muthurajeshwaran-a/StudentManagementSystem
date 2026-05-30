using StudentManagementSystem.Data;
using StudentManagementSystem.Interfaces;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Student> GetAll()
        {
            return _context.Students.ToList();
        }

        public Student GetById(int id)
        {
            return _context.Students.Find(id);
        }

        public void Add(Student student)
        {
            _context.Students.Add(student);

            _context.SaveChanges();
        }

        public void Update(Student student)
        {
            _context.Students.Update(student);

            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var student = _context.Students.Find(id);

            if (student != null)
            {
                _context.Students.Remove(student);

                _context.SaveChanges();
            }
        }

        public List<Student> Search(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return _context.Students.ToList();
            }

            searchText = searchText.Trim().ToLower();

            return _context.Students
                .Where(x =>
                    x.FirstName.ToLower().Contains(searchText) ||
                    x.LastName.ToLower().Contains(searchText) ||
                    x.Department.ToLower().Contains(searchText))
                .ToList();
        }
        public bool EmailExists(string email)
        {
            return _context.Students
                .Any(x => x.Email == email);
        }
    }
}