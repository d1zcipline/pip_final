using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace StudentManagementApp.Pages.Users
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly string _connectionString;

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string FullName { get; set; }

        [BindProperty]
        public string Password { get; set; }

        [BindProperty]
        public string Role { get; set; } = "User";

        public string ErrorMessage { get; set; }

        public CreateModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(FullName))
            {
                ErrorMessage = "Все поля обязательны для заполнения";
                return Page();
            }

            if (Password.Length < 6)
            {
                ErrorMessage = "Пароль должен содержать не менее 6 символов";
                return Page();
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // Проверка существования пользователя
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                    SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                    checkCommand.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = Username;

                    int exists = (int)checkCommand.ExecuteScalar();

                    if (exists > 0)
                    {
                        ErrorMessage = "Пользователь с таким логином уже существует";
                        return Page();
                    }

                    // Создание пользователя
                    string insertQuery = @"INSERT INTO Users (Username, PasswordHash, FullName, Role) 
                                          VALUES (@Username, @Password, @FullName, @Role)";

                    SqlCommand insertCommand = new SqlCommand(insertQuery, connection);
                    insertCommand.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = Username;
                    insertCommand.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = Password;
                    insertCommand.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = FullName;
                    insertCommand.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = Role;

                    insertCommand.ExecuteNonQuery();
                }

                TempData["Message"] = $"Пользователь {Username} ({Role}) успешно создан";
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка при создании: {ex.Message}";
                return Page();
            }
        }
    }
}
