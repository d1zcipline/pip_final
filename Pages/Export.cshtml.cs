using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;
using System.Text;
using System.Text.Json;

namespace StudentManagementApp.Pages
{
    [Authorize]
    public class ExportModel : PageModel
    {
        private readonly StudentDataAccess _dataAccess;

        public int TotalStudents { get; set; }
        public string LastExportDate { get; set; }

        public ExportModel(StudentDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public void OnGet()
        {
            var students = _dataAccess.GetAllStudents();
            TotalStudents = students.Count;
            LastExportDate = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        }

        public IActionResult OnGetExportCsv()
        {
            var students = _dataAccess.GetAllStudents();
            var csv = new StringBuilder();

            // Заголовки
            csv.AppendLine("ID,Имя,Фамилия,Email,Возраст");

            // Данные
            foreach (var student in students)
            {
                csv.AppendLine($"{student.Id},{student.FirstName},{student.LastName},{student.Email},{student.Age}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", $"students_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }

        public IActionResult OnGetExportTxt()
        {
            var students = _dataAccess.GetAllStudents();
            var txt = new StringBuilder();

            txt.AppendLine("=== СПИСОК СТУДЕНТОВ ===");
            txt.AppendLine($"Дата экспорта: {DateTime.Now:dd.MM.yyyy HH:mm}");
            txt.AppendLine($"Всего студентов: {students.Count}");
            txt.AppendLine(new string('-', 80));

            foreach (var student in students)
            {
                txt.AppendLine($"ID: {student.Id}");
                txt.AppendLine($"Имя: {student.FirstName}");
                txt.AppendLine($"Фамилия: {student.LastName}");
                txt.AppendLine($"Email: {student.Email}");
                txt.AppendLine($"Возраст: {student.Age}");
                txt.AppendLine(new string('-', 80));
            }

            var bytes = Encoding.UTF8.GetBytes(txt.ToString());
            return File(bytes, "text/plain", $"students_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
        }

        public IActionResult OnGetExportJson()
        {
            var students = _dataAccess.GetAllStudents();
            var json = JsonSerializer.Serialize(students, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            var bytes = Encoding.UTF8.GetBytes(json);
            return File(bytes, "application/json", $"students_{DateTime.Now:yyyyMMdd_HHmmss}.json");
        }
    }
}
