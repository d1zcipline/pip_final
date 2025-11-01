using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;

namespace StudentManagementApp.Pages.Students
{
    [Authorize(Roles = "Admin,Teacher")]
    public class EditModel : PageModel
    {
        private readonly StudentDataAccess _dataAccess;

        [BindProperty]
        public Student Student { get; set; }

        public string ErrorMessage { get; set; }

        public EditModel(StudentDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public IActionResult OnGet(int id)
        {
            Student = _dataAccess.GetStudentById(id);

            if (Student == null)
            {
                return NotFound();
            }

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                _dataAccess.UpdateStudent(
                    id,
                    Student.FirstName,
                    Student.LastName,
                    Student.Email,
                    Student.Age
                );

                TempData["Message"] = $"Студент {Student.FirstName} {Student.LastName} успешно обновлен";
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка при обновлении: {ex.Message}";
                return Page();
            }
        }
    }
}
