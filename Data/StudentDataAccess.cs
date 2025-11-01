using Microsoft.Data.SqlClient;
using System.Data;

namespace StudentManagementApp.Data
{
    public class StudentDataAccess
    {
        private readonly string _connectionString;

        // Конструктор принимает строку подключения через dependency injection
        public StudentDataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // CREATE - Добавление нового студента
        public int AddStudent(string firstName, string lastName, string email, int age)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO Students (FirstName, LastName, Email, Age) VALUES (@FirstName, @LastName, @Email, @Age)";

                SqlCommand command = new SqlCommand(query, connection);

                // ИСПРАВЛЕНО: Явное указание типов для корректной работы с кириллицей
                command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = firstName;
                command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = lastName;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                command.Parameters.Add("@Age", SqlDbType.Int).Value = age;

                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        // READ - Получение всех студентов
        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, FirstName, LastName, Email, Age FROM Students";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(new Student
                        {
                            Id = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            Email = reader.GetString(3),
                            Age = reader.GetInt32(4)
                        });
                    }
                }
            }

            return students;
        }

        // READ - Получение студента по ID
        public Student GetStudentById(int id)
        {
            Student student = null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, FirstName, LastName, Email, Age FROM Students WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        student = new Student
                        {
                            Id = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            Email = reader.GetString(3),
                            Age = reader.GetInt32(4)
                        };
                    }
                }
            }

            return student;
        }

        // UPDATE - Обновление данных студента
        public int UpdateStudent(int id, string firstName, string lastName, string email, int age)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Students SET FirstName = @FirstName, LastName = @LastName, Email = @Email, Age = @Age WHERE Id = @Id";

                SqlCommand command = new SqlCommand(query, connection);

                // ИСПРАВЛЕНО: Явное указание типов
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = firstName;
                command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = lastName;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                command.Parameters.Add("@Age", SqlDbType.Int).Value = age;

                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        // DELETE - Удаление студента
        public int DeleteStudent(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Students WHERE Id = @Id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
    }

    // Модель данных студента
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
    }
    // Модель курса
    public class Course
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public int Credits { get; set; }
        public int Semester { get; set; }
        public string? Description { get; set; }  // Nullable
    }


    // Модель записи на курс
    public class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string Grade { get; set; }
        public string Status { get; set; }

        // Навигационные свойства
        public Student Student { get; set; }
        public Course Course { get; set; }
    }
}
