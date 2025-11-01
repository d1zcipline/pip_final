using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace StudentManagementApp.Pages.Courses
{
    [Authorize(Roles = "Admin,Teacher")]
    public class EnrollModel : PageModel
    {
        private readonly CourseDataAccess _courseDataAccess;
        private readonly StudentDataAccess _studentDataAccess;
        private readonly string _connectionString;

        public Course Course { get; set; }
        public List<Student> AllStudents { get; set; } = new List<Student>();
        public List<Student> EnrolledStudents { get; set; } = new List<Student>();
        public List<Student> AvailableStudents { get; set; } = new List<Student>();

        [TempData]
        public string Message { get; set; }

        public EnrollModel(CourseDataAccess courseDataAccess, StudentDataAccess studentDataAccess, IConfiguration configuration)
        {
            _courseDataAccess = courseDataAccess;
            _studentDataAccess = studentDataAccess;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult OnGet(int id)
        {
            Course = _courseDataAccess.GetCourseById(id);

            if (Course == null)
            {
                return NotFound();
            }

            LoadStudents(id);
            return Page();
        }

        public IActionResult OnPostAddEnrollment(int id, int studentId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    // Проверяем, не записан ли студент уже
                    string checkQuery = "SELECT COUNT(*) FROM Enrollments WHERE StudentId = @StudentId AND CourseId = @CourseId";
                    SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                    checkCommand.Parameters.AddWithValue("@StudentId", studentId);
                    checkCommand.Parameters.AddWithValue("@CourseId", id);

                    connection.Open();

                    if ((int)checkCommand.ExecuteScalar() > 0)
                    {
                        Message = "Студент уже записан на этот курс";
                        return RedirectToPage(new { id });
                    }

                    // Добавляем запись
                    string insertQuery = "INSERT INTO Enrollments (StudentId, CourseId) VALUES (@StudentId, @CourseId)";
                    SqlCommand insertCommand = new SqlCommand(insertQuery, connection);
                    insertCommand.Parameters.AddWithValue("@StudentId", studentId);
                    insertCommand.Parameters.AddWithValue("@CourseId", id);

                    insertCommand.ExecuteNonQuery();
                }

                Message = "Студент успешно записан на курс";
                return RedirectToPage(new { id });
            }
            catch (Exception ex)
            {
                Message = $"Ошибка при записи: {ex.Message}";
                return RedirectToPage(new { id });
            }
        }

        public IActionResult OnPostRemoveEnrollment(int id, int studentId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    string deleteQuery = "DELETE FROM Enrollments WHERE StudentId = @StudentId AND CourseId = @CourseId";
                    SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection);
                    deleteCommand.Parameters.AddWithValue("@StudentId", studentId);
                    deleteCommand.Parameters.AddWithValue("@CourseId", id);

                    connection.Open();
                    deleteCommand.ExecuteNonQuery();
                }

                Message = "Студент успешно отписан от курса";
                return RedirectToPage(new { id });
            }
            catch (Exception ex)
            {
                Message = $"Ошибка при отписании: {ex.Message}";
                return RedirectToPage(new { id });
            }
        }

        private void LoadStudents(int courseId)
        {
            AllStudents = _studentDataAccess.GetAllStudents();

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

            // Получаем студентов, которые еще не записаны на этот курс
            var enrolledIds = EnrolledStudents.Select(s => s.Id).ToList();
            AvailableStudents = AllStudents.Where(s => !enrolledIds.Contains(s.Id)).ToList();
        }
    }
}
