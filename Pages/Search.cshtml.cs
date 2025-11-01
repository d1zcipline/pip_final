using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace StudentManagementApp.Pages
{
    [Authorize]
    public class SearchModel : PageModel
    {
        private readonly StudentDataAccess _dataAccess;
        private readonly CourseDataAccess _courseDataAccess;
        private readonly string _connectionString;

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }

        public List<Student> SearchResults { get; set; } = new List<Student>();
        public bool HasSearched { get; set; }
        public List<Course> AvailableCourses { get; set; } = new List<Course>();

        public SearchModel(StudentDataAccess dataAccess, CourseDataAccess courseDataAccess, IConfiguration configuration)
        {
            _dataAccess = dataAccess;
            _courseDataAccess = courseDataAccess;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void OnGet()
        {
            AvailableCourses = _courseDataAccess.GetAllCourses();

            if (!string.IsNullOrEmpty(SearchTerm))
            {
                HasSearched = true;
                var allStudents = _dataAccess.GetAllStudents();

                // Поиск по имени, фамилии или email (без учета регистра)
                SearchResults = allStudents
                    .Where(s =>
                        (s.FirstName != null && s.FirstName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        (s.LastName != null && s.LastName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        (s.Email != null && s.Email.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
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
