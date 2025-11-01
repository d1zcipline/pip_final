using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;

namespace StudentManagementApp.Pages.Courses
{
    [Authorize(Roles = "Admin,Teacher")]
    public class EditModel : PageModel
    {
        private readonly CourseDataAccess _dataAccess;

        [BindProperty]
        public Course Course { get; set; }

        public string ErrorMessage { get; set; }

        public EditModel(CourseDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public IActionResult OnGet(int id)
        {
            Course = _dataAccess.GetCourseById(id);

            if (Course == null)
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
                _dataAccess.UpdateCourse(
                    id,
                    Course.CourseName,
                    Course.CourseCode,
                    Course.Credits,
                    Course.Semester,
                    Course.Description ?? ""
                );

                TempData["Message"] = $"Курс {Course.CourseName} успешно обновлен";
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
