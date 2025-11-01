using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace StudentManagementApp.Pages.Students
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly StudentDataAccess _dataAccess;
        private readonly CourseDataAccess _courseDataAccess;
        private readonly string _connectionString;

        public Student Student { get; set; }
        public List<Course> EnrolledCourses { get; set; } = new List<Course>();
        public List<Course> AvailableCourses { get; set; } = new List<Course>();

        public DetailsModel(StudentDataAccess dataAccess, CourseDataAccess courseDataAccess, IConfiguration configuration)
        {
            _dataAccess = dataAccess;
            _courseDataAccess = courseDataAccess;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult OnGet(int id)
        {
            Student = _dataAccess.GetStudentById(id);

            if (Student == null)
            {
                return NotFound();
            }

            LoadEnrolledCourses(id);
            LoadAvailableCourses(id);
            return Page();
        }

        public IActionResult OnPostAddCourse(int id, int courseId)
        {
            if (id <= 0 || courseId <= 0)
            {
                TempData["Error"] = "Ошибка: неверные данные";
                return RedirectToPage(new { id });
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // Проверяем, не записан ли студент уже
                    string checkQuery = "SELECT COUNT(*) FROM Enrollments WHERE StudentId = @StudentId AND CourseId = @CourseId";
                    SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                    checkCommand.Parameters.AddWithValue("@StudentId", id);
                    checkCommand.Parameters.AddWithValue("@CourseId", courseId);

                    if ((int)checkCommand.ExecuteScalar() > 0)
                    {
                        TempData["Error"] = "Студент уже записан на этот курс";
                        return RedirectToPage(new { id });
                    }

                    // Добавляем запись
                    string insertQuery = "INSERT INTO Enrollments (StudentId, CourseId) VALUES (@StudentId, @CourseId)";
                    SqlCommand insertCommand = new SqlCommand(insertQuery, connection);
                    insertCommand.Parameters.AddWithValue("@StudentId", id);
                    insertCommand.Parameters.AddWithValue("@CourseId", courseId);

                    insertCommand.ExecuteNonQuery();
                }

                TempData["Message"] = "Студент успешно добавлен на курс";
                return RedirectToPage(new { id });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Ошибка при добавлении: {ex.Message}";
                return RedirectToPage(new { id });
            }
        }

        public IActionResult OnPostRemoveCourse(int id, int courseId)
        {
            if (id <= 0 || courseId <= 0)
            {
                TempData["Error"] = "Ошибка: неверные данные";
                return RedirectToPage(new { id });
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    string deleteQuery = "DELETE FROM Enrollments WHERE StudentId = @StudentId AND CourseId = @CourseId";
                    SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection);
                    deleteCommand.Parameters.AddWithValue("@StudentId", id);
                    deleteCommand.Parameters.AddWithValue("@CourseId", courseId);

                    connection.Open();
                    deleteCommand.ExecuteNonQuery();
                }

                TempData["Message"] = "Студент успешно отписан от курса";
                return RedirectToPage(new { id });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Ошибка при отписании: {ex.Message}";
                return RedirectToPage(new { id });
            }
        }

        private void LoadEnrolledCourses(int studentId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT c.Id, c.CourseName, c.CourseCode, c.Credits, c.Semester, c.Description
                    FROM Courses c
                    INNER JOIN Enrollments e ON c.Id = e.CourseId
                    WHERE e.StudentId = @StudentId
                    ORDER BY c.CourseName";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@StudentId", studentId);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        EnrolledCourses.Add(new Course
                        {
                            Id = reader.GetInt32(0),
                            CourseName = reader.GetString(1),
                            CourseCode = reader.GetString(2),
                            Credits = reader.GetInt32(3),
                            Semester = reader.GetInt32(4),
                            Description = reader.IsDBNull(5) ? null : reader.GetString(5)
                        });
                    }
                }
            }
        }

        private void LoadAvailableCourses(int studentId)
        {
            var allCourses = _courseDataAccess.GetAllCourses();
            var enrolledIds = EnrolledCourses.Select(c => c.Id).ToList();

            AvailableCourses = allCourses.Where(c => !enrolledIds.Contains(c.Id)).ToList();
        }
    }
}
