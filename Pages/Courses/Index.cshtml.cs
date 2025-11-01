using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;
using Microsoft.Data.SqlClient;

namespace StudentManagementApp.Pages.Courses
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly CourseDataAccess _dataAccess;
        private readonly string _connectionString;

        public List<Course> Courses { get; set; } = new List<Course>();
        public Dictionary<int, int> EnrollmentCounts { get; set; } = new Dictionary<int, int>();

        public IndexModel(CourseDataAccess dataAccess, IConfiguration configuration)
        {
            _dataAccess = dataAccess;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void OnGet()
        {
            Courses = _dataAccess.GetAllCourses();

            // ѕолучаем количество студентов дл€ каждого курса
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT CourseId, COUNT(*) as StudentCount 
                    FROM Enrollments 
                    GROUP BY CourseId";

                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        EnrollmentCounts[reader.GetInt32(0)] = reader.GetInt32(1);
                    }
                }
            }
        }
    }
}
