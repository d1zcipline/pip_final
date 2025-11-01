-- Удаление всех записей
DELETE FROM Students;

-- Добавление данных с префиксом N
INSERT INTO Students (FirstName, LastName, Email, Age) 
VALUES 
    (N'Иван', N'Иванов', N'ivanov@mail.ru', 20),
    (N'Мария', N'Петрова', N'petrova@mail.ru', 22),
    (N'Алексей', N'Сидоров', N'sidorov@mail.ru', 21),
    (N'Елена', N'Смирнова', N'smirnova@mail.ru', 23),
    (N'Дмитрий', N'Кузнецов', N'kuznetsov@mail.ru', 19);
