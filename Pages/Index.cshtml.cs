using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;

namespace StudentManagementApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly StudentDataAccess _studentDataAccess;
        private readonly CourseDataAccess _courseDataAccess;

        public int TotalStudents { get; set; }
        public int TotalCourses { get; set; }
        public int TotalEnrollments { get; set; }
        public double AverageAge { get; set; }

        public IndexModel(StudentDataAccess studentDataAccess, CourseDataAccess courseDataAccess)
        {
            _studentDataAccess = studentDataAccess;
            _courseDataAccess = courseDataAccess;
        }

        public void OnGet()
        {
            var students = _studentDataAccess.GetAllStudents();
            var courses = _courseDataAccess.GetAllCourses();

            TotalStudents = students.Count;
            TotalCourses = courses.Count;
            AverageAge = students.Count > 0 ? students.Average(s => s.Age) : 0;

            // Подсчет enrollments
            using (var connection = new Microsoft.Data.SqlClient.SqlConnection(
                _studentDataAccess.GetType().GetField("_connectionString",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.GetValue(_studentDataAccess) as string))
            {
                connection.Open();
                var command = new Microsoft.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM Enrollments", connection);
                TotalEnrollments = (int)command.ExecuteScalar();
            }
        }
    }
}
