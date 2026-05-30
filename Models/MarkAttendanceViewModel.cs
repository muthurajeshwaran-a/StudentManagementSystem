using StudentManagementSystem.Models;

namespace StudentManagementSystem.ViewModels
{
    public class MarkAttendanceViewModel
    {
        public DateTime AttendanceDate { get; set; }

        public List<AttendanceEntryViewModel> AttendanceList { get; set; }
            = new List<AttendanceEntryViewModel>();

        public List<Student> Students { get; set; }
            = new List<Student>();
    }
}