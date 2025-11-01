CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL DEFAULT 'User',
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- Добавьте тестового пользователя (пароль: admin123)
-- Hash для "admin123" (это упрощенный пример, в реальности используйте BCrypt)
INSERT INTO Users (Username, PasswordHash, FullName, Role)
VALUES (N'admin', N'admin123', N'Администратор', N'Admin');
