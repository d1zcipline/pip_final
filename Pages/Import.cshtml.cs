using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementApp.Data;
using System.Text;

namespace StudentManagementApp.Pages
{
    [Authorize]
    public class ImportModel : PageModel
    {
        private readonly StudentDataAccess _dataAccess;
        public ImportResult ImportResult { get; set; }

        public ImportModel(StudentDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ImportResult = new ImportResult
                {
                    Success = false,
                    Errors = new List<string> { "Файл не выбран" }
                };
                return Page();
            }

            ImportResult = new ImportResult();

            try
            {
                using (var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8))
                {
                    int lineNumber = 0;

                    while (!reader.EndOfStream)
                    {
                        lineNumber++;
                        var line = await reader.ReadLineAsync();

                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        var values = line.Split(',');

                        if (values.Length != 4)
                        {
                            ImportResult.Errors.Add($"Строка {lineNumber}: Неверное количество колонок");
                            ImportResult.ErrorCount++;
                            continue;
                        }

                        try
                        {
                            var firstName = values[0].Trim();
                            var lastName = values[1].Trim();
                            var email = values[2].Trim();
                            var age = int.Parse(values[3].Trim());

                            _dataAccess.AddStudent(firstName, lastName, email, age);
                            ImportResult.SuccessCount++;
                        }
                        catch (Exception ex)
                        {
                            ImportResult.Errors.Add($"Строка {lineNumber}: {ex.Message}");
                            ImportResult.ErrorCount++;
                        }
                    }
                }

                ImportResult.Success = ImportResult.ErrorCount == 0;
            }
            catch (Exception ex)
            {
                ImportResult.Success = false;
                ImportResult.Errors.Add($"Ошибка чтения файла: {ex.Message}");
            }

            return Page();
        }

        public IActionResult OnGetDownloadTemplate()
        {
            var template = "Имя,Фамилия,Email,Возраст\nИван,Иванов,ivanov@mail.ru,20\nМария,Петрова,petrova@mail.ru,22";
            var bytes = Encoding.UTF8.GetBytes(template);
            return File(bytes, "text/csv", "template.csv");
        }
    }

    public class ImportResult
    {
        public bool Success { get; set; }
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
