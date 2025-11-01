using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Security.Claims;

namespace StudentManagementApp.Pages
{
    public class LoginModel : PageModel
    {
        private readonly string _connectionString;

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public LoginModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void OnGet()
        {
            // ≈сли пользователь уже авторизован, перенаправл€ем на главную
            if (User.Identity.IsAuthenticated)
            {
                Response.Redirect("/");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "¬ведите им€ пользовател€ и пароль";
                return Page();
            }

            // ѕроверка пользовател€ в базе данных
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, FullName, Role FROM Users WHERE Username = @Username AND PasswordHash = @Password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", Username);
                command.Parameters.AddWithValue("@Password", Password);

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // —оздаем claims дл€ пользовател€
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.Name, Username),
                            new Claim(ClaimTypes.GivenName, reader.GetString(1)),
                            new Claim(ClaimTypes.Role, reader.GetString(2))
                        };

                        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var authProperties = new AuthenticationProperties
                        {
                            IsPersistent = true,
                            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                        };

                        await HttpContext.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            new ClaimsPrincipal(claimsIdentity),
                            authProperties);

                        return RedirectToPage("/Index");
                    }
                }
            }

            ErrorMessage = "Ќеверное им€ пользовател€ или пароль";
            return Page();
        }
    }
}
