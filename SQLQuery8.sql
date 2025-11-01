-- Проверка дубликатов в Enrollments
SELECT 
    StudentId, 
    CourseId, 
    COUNT(*) AS Количество
FROM Enrollments
GROUP BY StudentId, CourseId
HAVING COUNT(*) > 1;

-- Если запрос не вернул строк — дубликатов нет!
