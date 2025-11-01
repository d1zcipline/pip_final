using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;

namespace StudentManagementApp.Pages.Courses
{
    [Authorize(Roles = "Admin,Teacher")]
    public class CreateModel : PageModel
    {
        private readonly CourseDataAccess _dataAccess;

        [BindProperty]
        public Course Course { get; set; }

        public string ErrorMessage { get; set; }

        public CreateModel(CourseDataAccess dataAccess)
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
                _dataAccess.AddCourse(
                    Course.CourseName,
                    Course.CourseCode,
                    Course.Credits,
                    Course.Semester,
                    Course.Description ?? ""
                );

                TempData["Message"] = $"Курс {Course.CourseName} успешно создан";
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
