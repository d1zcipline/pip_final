using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace StudentManagementApp.Pages.Users
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly string _connectionString;

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string FullName { get; set; }

        [BindProperty]
        public string NewPassword { get; set; }

        [BindProperty]
        public string Role { get; set; }

        public string ErrorMessage { get; set; }

        public EditModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult OnGet(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT Username, FullName, Role FROM Users WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Username = reader.GetString(0);
                        FullName = reader.GetString(1);
                        Role = reader.GetString(2);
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
            if (!string.IsNullOrEmpty(NewPassword) && NewPassword.Length < 6)
            {
                ErrorMessage = "Пароль должен быть не менее 6 символов";
                return Page();
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    string updateQuery;

                    if (string.IsNullOrEmpty(NewPassword))
                    {
                        updateQuery = @"UPDATE Users SET FullName = @FullName, Role = @Role WHERE Id = @Id";
                    }
                    else
                    {
                        updateQuery = @"UPDATE Users SET FullName = @FullName, Role = @Role, PasswordHash = @Password WHERE Id = @Id";
                    }

                    SqlCommand command = new SqlCommand(updateQuery, connection);
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = FullName;
                    command.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = Role;

                    if (!string.IsNullOrEmpty(NewPassword))
                    {
                        command.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = NewPassword;
                    }

                    command.ExecuteNonQuery();
                }

                TempData["Message"] = "Пользователь успешно обновлен";
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка: {ex.Message}";
                return Page();
            }
        }
    }
}
