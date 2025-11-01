using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;
using Microsoft.Data.SqlClient;

namespace StudentManagementApp.Pages.Courses
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly CourseDataAccess _courseDataAccess;
        private readonly string _connectionString;

        public Course Course { get; set; }
        public List<Student> EnrolledStudents { get; set; } = new List<Student>();

        public DetailsModel(CourseDataAccess courseDataAccess, IConfiguration configuration)
        {
            _courseDataAccess = courseDataAccess;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult OnGet(int id)
        {
            Course = _courseDataAccess.GetCourseById(id);

            if (Course == null)
            {
                return NotFound();
            }

            LoadEnrolledStudents(id);
            return Page();
        }

        private void LoadEnrolledStudents(int courseId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT s.Id, s.FirstName, s.LastName, s.Email, s.Age
                    FROM Students s
                    INNER JOIN Enrollments e ON s.Id = e.StudentId
                    WHERE e.CourseId = @CourseId
                    ORDER BY s.LastName, s.FirstName";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CourseId", courseId);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        EnrolledStudents.Add(new Student
                        {
                            Id = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            Email = reader.GetString(3),
                            Age = reader.GetInt32(4)
                        });
                    }
                }
            }
        }
    }
}
