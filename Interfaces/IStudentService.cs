using StudentManagementSystem.Models;

namespace StudentManagementSystem.Interfaces
{
    public interface IStudentService
    {
        List<Student> GetStudents();

        Student GetStudent(int id);

        void CreateStudent(Student student);

        void UpdateStudent(Student student);

        void DeleteStudent(int id);

        List<Student> SearchStudents(string searchText);
        bool IsEmailExists(string email);
    }
}