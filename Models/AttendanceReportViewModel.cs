using StudentManagementSystem.Models;

namespace StudentManagementSystem.ViewModels
{
    public class AttendanceReportViewModel
    {
        public int? StudentId { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public List<Student> Students { get; set; }

        public List<Attendance> AttendanceRecords { get; set; }

        public int PresentCount { get; set; }

        public int AbsentCount { get; set; }

        public int LateCount { get; set; }

        public double AttendancePercentage { get; set; }
    }
}