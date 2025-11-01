-- Автоматическая вставка: каждый студент записывается на курсы 1, 2 и 3
INSERT INTO Enrollments (StudentId, CourseId, EnrollmentDate, Grade, Status)
SELECT 
    s.Id,                   -- Автоматически берет ID каждого студента
    1,                      -- Курс 1
    '2024-09-01',
    N'A',
    'Active'
FROM Students s;

INSERT INTO Enrollments (StudentId, CourseId, EnrollmentDate, Grade, Status)
SELECT 
    s.Id,
    2,                      -- Курс 2
    '2024-09-01',
    N'B',
    'Active'
FROM Students s;

INSERT INTO Enrollments (StudentId, CourseId, EnrollmentDate, Grade, Status)
SELECT 
    s.Id,
    3,                      -- Курс 3
    '2024-09-01',
    N'B+',
    'Active'
FROM Students s;
