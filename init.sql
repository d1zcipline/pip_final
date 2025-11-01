-- Создание таблицы пользователей
CREATE TABLE IF NOT EXISTS Users (
    Id SERIAL PRIMARY KEY,
    Username VARCHAR(50) UNIQUE NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Role VARCHAR(20) NOT NULL,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Создание таблицы студентов
CREATE TABLE IF NOT EXISTS Students (
    Id SERIAL PRIMARY KEY,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    Age INT NOT NULL CHECK (Age >= 16 AND Age <= 100),
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Создание таблицы курсов
CREATE TABLE IF NOT EXISTS Courses (
    Id SERIAL PRIMARY KEY,
    CourseName VARCHAR(100) NOT NULL,
    CourseCode VARCHAR(20) UNIQUE NOT NULL,
    Credits INT NOT NULL CHECK (Credits >= 1 AND Credits <= 10),
    Semester INT NOT NULL CHECK (Semester >= 1 AND Semester <= 8),
    Description TEXT,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Создание таблицы записей на курсы
CREATE TABLE IF NOT EXISTS Enrollments (
    Id SERIAL PRIMARY KEY,
    StudentId INT NOT NULL,
    CourseId INT NOT NULL,
    EnrolledDate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (StudentId) REFERENCES Students(Id) ON DELETE CASCADE,
    FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE,
    UNIQUE (StudentId, CourseId)
);

-- Создание администратора по умолчанию
INSERT INTO Users (Username, PasswordHash, FullName, Role)
VALUES ('admin', 'admin123', 'Администратор системы', 'Admin')
ON CONFLICT (Username) DO NOTHING;

-- Создание индексов
CREATE INDEX IF NOT EXISTS idx_enrollments_student ON Enrollments(StudentId);
CREATE INDEX IF NOT EXISTS idx_enrollments_course ON Enrollments(CourseId);
CREATE INDEX IF NOT EXISTS idx_students_email ON Students(Email);
CREATE INDEX IF NOT EXISTS idx_courses_code ON Courses(CourseCode);
