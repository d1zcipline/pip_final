using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;

namespace StudentManagementApp.Pages.Students
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly StudentDataAccess _dataAccess;

        public Student Student { get; set; }

        public DeleteModel(StudentDataAccess dataAccess)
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
            try
            {
                _dataAccess.DeleteStudent(id);
                TempData["Message"] = "Студент успешно удален";
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                return Page();
            }
        }
    }
}
