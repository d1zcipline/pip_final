using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;
using Microsoft.Data.SqlClient;

namespace StudentManagementApp.Pages.Courses
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly CourseDataAccess _dataAccess;
        private readonly string _connectionString;

        public Course Course { get; set; }
        public int StudentCount { get; set; }

        public DeleteModel(CourseDataAccess dataAccess, IConfiguration configuration)
        {
            _dataAccess = dataAccess;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult OnGet(int id)
        {
            Course = _dataAccess.GetCourseById(id);

            if (Course == null)
            {
                return NotFound();
            }

            // Получаем количество студентов на этом курсе
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(*) FROM Enrollments WHERE CourseId = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                StudentCount = (int)command.ExecuteScalar();
            }

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            try
            {
                _dataAccess.DeleteCourse(id);
                TempData["Message"] = "Курс успешно удален";
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                return Page();
            }
        }
    }
}
