using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;

namespace StudentManagementApp.Pages.Students
{
    [Authorize(Roles = "Admin,Teacher")]
    public class CreateModel : PageModel
    {
        private readonly StudentDataAccess _dataAccess;

        [BindProperty]
        public Student Student { get; set; }

        public string ErrorMessage { get; set; }

        public CreateModel(StudentDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                _dataAccess.AddStudent(
                    Student.FirstName,
                    Student.LastName,
                    Student.Email,
                    Student.Age
                );

                TempData["Message"] = $"Студент {Student.FirstName} {Student.LastName} успешно добавлен";
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка при добавлении: {ex.Message}";
                return Page();
            }
        }
    }
}
