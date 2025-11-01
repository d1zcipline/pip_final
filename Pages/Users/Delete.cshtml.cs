using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace StudentManagementApp.Pages.Users
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly string _connectionString;

        public UserInfo User { get; set; }

        public DeleteModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult OnGet(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, Username, FullName, Role FROM Users WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        User = new UserInfo
                        {
                            Id = reader.GetInt32(0),
                            Username = reader.GetString(1),
                            FullName = reader.GetString(2),
                            Role = reader.GetString(3)
                        };
                    }
                    else
                    {
                        return NotFound();
                    }
                }
            }

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string deleteQuery = "DELETE FROM Users WHERE Id = @Id";
                SqlCommand command = new SqlCommand(deleteQuery, connection);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();
                command.ExecuteNonQuery();
            }

            TempData["Message"] = "Пользователь удален";
            return RedirectToPage("Index");
        }
    }
}
