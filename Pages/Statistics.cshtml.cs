using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;
using Microsoft.Data.SqlClient;

namespace StudentManagementApp.Pages
{
    [Authorize]
    public class StatisticsModel : PageModel
    {
        private readonly StudentDataAccess _studentDataAccess;
        private readonly CourseDataAccess _courseDataAccess;
        private readonly string _connectionString;

        public int TotalStudents { get; set; }
        public int TotalCourses { get; set; }
        public int TotalEnrollments { get; set; }
        public double AverageAge { get; set; }

        // Возрастные группы
        public int YoungStudents { get; set; }      // 18-20 лет
        public int MiddleAgeStudents { get; set; }  // 21-23 лет
        public int OlderStudents { get; set; }      // 24+ лет

        // Популярные курсы
        public List<CourseStatistic> PopularCourses { get; set; } = new List<CourseStatistic>();

        public StatisticsModel(StudentDataAccess studentDataAccess, CourseDataAccess courseDataAccess, IConfiguration configuration)
        {
            _studentDataAccess = studentDataAccess;
            _courseDataAccess = courseDataAccess;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void OnGet()
        {
            // Получаем базовую статистику
            var students = _studentDataAccess.GetAllStudents();
            var courses = _courseDataAccess.GetAllCourses();

            TotalStudents = students.Count;
            TotalCourses = courses.Count;
            AverageAge = students.Count > 0 ? students.Average(s => s.Age) : 0;

            // Подсчет возрастных групп
            YoungStudents = students.Count(s => s.Age >= 18 && s.Age <= 20);
            MiddleAgeStudents = students.Count(s => s.Age >= 21 && s.Age <= 23);
            OlderStudents = students.Count(s => s.Age >= 24);

            // Получаем количество Enrollments
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                // Общее количество записей на курсы
                string enrollmentsQuery = "SELECT COUNT(*) FROM Enrollments";
                SqlCommand enrollmentsCommand = new SqlCommand(enrollmentsQuery, connection);
                TotalEnrollments = (int)enrollmentsCommand.ExecuteScalar();

                // Популярные курсы
                string popularCoursesQuery = @"
                    SELECT 
                        c.Id,
                        c.CourseName,
                        c.CourseCode,
                        COUNT(e.Id) AS EnrollmentCount
                    FROM Courses c
                    LEFT JOIN Enrollments e ON c.Id = e.CourseId
                    GROUP BY c.Id, c.CourseName, c.CourseCode
                    ORDER BY COUNT(e.Id) DESC";

                SqlCommand popularCoursesCommand = new SqlCommand(popularCoursesQuery, connection);
                using (SqlDataReader reader = popularCoursesCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        PopularCourses.Add(new CourseStatistic
                        {
                            CourseId = reader.GetInt32(0),
                            CourseName = reader.GetString(1),
                            CourseCode = reader.GetString(2),
                            EnrollmentCount = reader.GetInt32(3)
                        });
                    }
                }
            }
        }
    }

    public class CourseStatistic
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public int EnrollmentCount { get; set; }
    }
}
