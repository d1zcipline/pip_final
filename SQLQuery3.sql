-- Создание таблицы Courses (Курсы)
CREATE TABLE Courses (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CourseName NVARCHAR(100) NOT NULL,
    CourseCode NVARCHAR(20) NOT NULL,
    Credits INT NOT NULL,
    Semester INT NOT NULL,
    Description NVARCHAR(500) NULL
);

-- Создание таблицы Enrollments (Записи на курсы) - связь между студентами и курсами
CREATE TABLE Enrollments (
    Id INT PRIMARY KEY IDENTITY(1,1),
    StudentId INT NOT NULL,
    CourseId INT NOT NULL,
    EnrollmentDate DATE NOT NULL,
    Grade NVARCHAR(5) NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
    FOREIGN KEY (StudentId) REFERENCES Students(Id) ON DELETE CASCADE,
    FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE
);

-- Добавление тестовых данных в таблицу Courses
INSERT INTO Courses (CourseName, CourseCode, Credits, Semester, Description) 
VALUES 
    (N'Математический анализ', N'MATH-101', 4, 1, N'Основы математического анализа: пределы, производные, интегралы'),
    (N'Программирование на C#', N'CS-201', 5, 2, N'Объектно-ориентированное программирование на языке C#'),
    (N'Базы данных', N'DB-301', 4, 3, N'Проектирование и разработка реляционных баз данных'),
    (N'Веб-разработка', N'WEB-202', 5, 2, N'Разработка веб-приложений на ASP.NET Core'),
    (N'Алгоритмы и структуры данных', N'CS-102', 4, 1, N'Основные алгоритмы и структуры данных');

-- Добавление тестовых записей на курсы (связь студентов с курсами)
INSERT INTO Enrollments (StudentId, CourseId, EnrollmentDate, Grade, Status)
VALUES 
    (1, 1, '2024-09-01', N'A', 'Active'),
    (1, 2, '2024-09-01', N'B', 'Active'),
    (2, 1, '2024-09-01', N'A', 'Active'),
    (2, 3, '2024-09-01', N'B+', 'Active'),
    (3, 2, '2024-09-01', N'A-', 'Active'),
    (3, 4, '2024-09-01', N'B', 'Active');
