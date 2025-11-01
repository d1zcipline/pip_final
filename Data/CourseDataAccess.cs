using Microsoft.Data.SqlClient;
using System.Data;

namespace StudentManagementApp.Data
{
    public class CourseDataAccess
    {
        private readonly string _connectionString;

        public CourseDataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // CREATE - Добавление нового курса
        public int AddCourse(string courseName, string courseCode, int credits, int semester, string description)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Courses (CourseName, CourseCode, Credits, Semester, Description) 
                                VALUES (@CourseName, @CourseCode, @Credits, @Semester, @Description)";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.Add("@CourseName", SqlDbType.NVarChar, 100).Value = courseName;
                command.Parameters.Add("@CourseCode", SqlDbType.NVarChar, 20).Value = courseCode;
                command.Parameters.Add("@Credits", SqlDbType.Int).Value = credits;
                command.Parameters.Add("@Semester", SqlDbType.Int).Value = semester;
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value =
                    string.IsNullOrEmpty(description) ? (object)DBNull.Value : description;

                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        // READ - Получение всех курсов
        public List<Course> GetAllCourses()
        {
            List<Course> courses = new List<Course>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, CourseName, CourseCode, Credits, Semester, Description FROM Courses";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        courses.Add(new Course
                        {
                            Id = reader.GetInt32(0),
                            CourseName = reader.GetString(1),
                            CourseCode = reader.GetString(2),
                            Credits = reader.GetInt32(3),
                            Semester = reader.GetInt32(4),
                            Description = reader.IsDBNull(5) ? null : reader.GetString(5)
                        });
                    }
                }
            }

            return courses;
        }

        // READ - Получение курса по ID
        public Course GetCourseById(int id)
        {
            Course course = null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, CourseName, CourseCode, Credits, Semester, Description FROM Courses WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        course = new Course
                        {
                            Id = reader.GetInt32(0),
                            CourseName = reader.GetString(1),
                            CourseCode = reader.GetString(2),
                            Credits = reader.GetInt32(3),
                            Semester = reader.GetInt32(4),
                            Description = reader.IsDBNull(5) ? null : reader.GetString(5)
                        };
                    }
                }
            }

            return course;
        }

        // UPDATE - Обновление курса
        public int UpdateCourse(int id, string courseName, string courseCode, int credits, int semester, string description)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Courses 
                                SET CourseName = @CourseName, 
                                    CourseCode = @CourseCode, 
                                    Credits = @Credits, 
                                    Semester = @Semester, 
                                    Description = @Description 
                                WHERE Id = @Id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                command.Parameters.Add("@CourseName", SqlDbType.NVarChar, 100).Value = courseName;
                command.Parameters.Add("@CourseCode", SqlDbType.NVarChar, 20).Value = courseCode;
                command.Parameters.Add("@Credits", SqlDbType.Int).Value = credits;
                command.Parameters.Add("@Semester", SqlDbType.Int).Value = semester;
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value =
                    string.IsNullOrEmpty(description) ? (object)DBNull.Value : description;

                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        // DELETE - Удаление курса
        public int DeleteCourse(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                // Сначала удаляем связанные записи в Enrollments
                string deleteEnrollments = "DELETE FROM Enrollments WHERE CourseId = @Id";
                SqlCommand enrollmentsCommand = new SqlCommand(deleteEnrollments, connection);
                enrollmentsCommand.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();
                enrollmentsCommand.ExecuteNonQuery();

                // Затем удаляем сам курс
                string deleteCourse = "DELETE FROM Courses WHERE Id = @Id";
                SqlCommand courseCommand = new SqlCommand(deleteCourse, connection);
                courseCommand.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                return courseCommand.ExecuteNonQuery();
            }
        }
    }
}
