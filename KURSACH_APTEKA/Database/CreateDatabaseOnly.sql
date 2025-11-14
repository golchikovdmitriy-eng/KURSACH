-- =============================================
-- Скрипт создания только базы данных
-- Выполните этот скрипт с правами администратора
-- =============================================

-- Создание базы данных
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'KURSACH_APTEKA_DB')
BEGIN
    CREATE DATABASE KURSACH_APTEKA_DB;
    PRINT 'База данных KURSACH_APTEKA_DB успешно создана!';
END
ELSE
BEGIN
    PRINT 'База данных KURSACH_APTEKA_DB уже существует.';
END
GO

