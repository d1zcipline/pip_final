using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;

namespace StudentManagementApp.Pages
{
    public class CompareModel : PageModel
    {
        private readonly StudentDataAccess _dataAccess;

        public List<Student> AllStudents { get; set; }
        public Student Student1 { get; set; }
        public Student Student2 { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Student1Id { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Student2Id { get; set; }

        public CompareModel(StudentDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public void OnGet()
        {
            AllStudents = _dataAccess.GetAllStudents();

            if (Student1Id > 0)
            {
                Student1 = _dataAccess.GetStudentById(Student1Id);
            }

            if (Student2Id > 0)
            {
                Student2 = _dataAccess.GetStudentById(Student2Id);
            }
        }
    }
}
