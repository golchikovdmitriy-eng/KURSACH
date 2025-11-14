-- Скрипт для добавления поля ImagePath в таблицу Products
-- Выполните этот скрипт в SQL Server Management Studio

USE KURSACH_APTEKA;
GO

-- Проверяем, существует ли поле ImagePath
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[KURSACH].[Products]') AND name = 'ImagePath')
BEGIN
    ALTER TABLE [KURSACH].[Products]
    ADD [ImagePath] NVARCHAR(500) NULL;
    
    PRINT 'Поле ImagePath успешно добавлено в таблицу Products';
END
ELSE
BEGIN
    PRINT 'Поле ImagePath уже существует в таблице Products';
END
GO


