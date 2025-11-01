using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace StudentManagementApp.Pages.Students
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly StudentDataAccess _dataAccess;
        private readonly CourseDataAccess _courseDataAccess;
        private readonly string _connectionString;

        public List<Student> Students { get; set; } = new List<Student>();
        public Dictionary<int, List<Course>> StudentCourses { get; set; } = new Dictionary<int, List<Course>>();
        public List<Course> AvailableCourses { get; set; } = new List<Course>();

        public IndexModel(StudentDataAccess dataAccess, CourseDataAccess courseDataAccess, IConfiguration configuration)
        {
            _dataAccess = dataAccess;
            _courseDataAccess = courseDataAccess;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void OnGet()
        {
            Students = _dataAccess.GetAllStudents();
            AvailableCourses = _courseDataAccess.GetAllCourses();

            // Получаем курсы для каждого студента
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT e.StudentId, c.Id, c.CourseName, c.CourseCode
                    FROM Enrollments e
                    INNER JOIN Courses c ON e.CourseId = c.Id
                    ORDER BY e.StudentId, c.CourseName";

                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int studentId = reader.GetInt32(0);

                        if (!StudentCourses.ContainsKey(studentId))
                        {
                            StudentCourses[studentId] = new List<Course>();
                        }

                        StudentCourses[studentId].Add(new Course
                        {
                            Id = reader.GetInt32(1),
                            CourseName = reader.GetString(2),
                            CourseCode = reader.GetString(3)
                        });
                    }
                }
            }
        }

        public IActionResult OnPostEnrollStudent(int studentId, int courseId)
        {
            if (studentId <= 0 || courseId <= 0)
            {
                TempData["Error"] = "Ошибка: неверные данные";
                return RedirectToPage();
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // Проверяем, не записан ли студент уже
                    string checkQuery = "SELECT COUNT(*) FROM Enrollments WHERE StudentId = @StudentId AND CourseId = @CourseId";
                    SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                    checkCommand.Parameters.AddWithValue("@StudentId", studentId);
                    checkCommand.Parameters.AddWithValue("@CourseId", courseId);

                    if ((int)checkCommand.ExecuteScalar() > 0)
                    {
                        TempData["Error"] = "Студент уже записан на этот курс";
                        return RedirectToPage();
                    }

                    // Добавляем запись
                    string insertQuery = "INSERT INTO Enrollments (StudentId, CourseId) VALUES (@StudentId, @CourseId)";
                    SqlCommand insertCommand = new SqlCommand(insertQuery, connection);
                    insertCommand.Parameters.AddWithValue("@StudentId", studentId);
                    insertCommand.Parameters.AddWithValue("@CourseId", courseId);

                    insertCommand.ExecuteNonQuery();
                }

                TempData["Message"] = "Студент успешно записан на курс";
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Ошибка при записи: {ex.Message}";
                return RedirectToPage();
            }
        }
    }
}
