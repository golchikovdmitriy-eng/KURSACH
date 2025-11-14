-- =============================================
-- Скрипт удаления всех таблиц базы данных
-- ВНИМАНИЕ: Этот скрипт удалит все данные!
-- =============================================

USE KURSACH_APTEKA_DB;
GO

-- Отключение проверки внешних ключей для упрощения удаления
SET NOCOUNT ON;
GO

-- Удаление таблиц в правильном порядке (сначала зависимые, потом основные)
-- Порядок важен из-за внешних ключей!

-- 1. Удаление зависимых таблиц (которые ссылаются на другие)
IF OBJECT_ID('[KURSACH].[StockMovements]', 'U') IS NOT NULL
BEGIN
    DROP TABLE [KURSACH].[StockMovements];
    PRINT 'Таблица [KURSACH].[StockMovements] удалена';
END
GO

IF OBJECT_ID('[KURSACH].[OrderItems]', 'U') IS NOT NULL
BEGIN
    DROP TABLE [KURSACH].[OrderItems];
    PRINT 'Таблица [KURSACH].[OrderItems] удалена';
END
GO

IF OBJECT_ID('[KURSACH].[Orders]', 'U') IS NOT NULL
BEGIN
    DROP TABLE [KURSACH].[Orders];
    PRINT 'Таблица [KURSACH].[Orders] удалена';
END
GO

IF OBJECT_ID('[KURSACH].[Products]', 'U') IS NOT NULL
BEGIN
    DROP TABLE [KURSACH].[Products];
    PRINT 'Таблица [KURSACH].[Products] удалена';
END
GO

-- 2. Удаление основных таблиц (на которые ссылаются другие)
IF OBJECT_ID('[KURSACH].[Customers]', 'U') IS NOT NULL
BEGIN
    DROP TABLE [KURSACH].[Customers];
    PRINT 'Таблица [KURSACH].[Customers] удалена';
END
GO

IF OBJECT_ID('[KURSACH].[Suppliers]', 'U') IS NOT NULL
BEGIN
    DROP TABLE [KURSACH].[Suppliers];
    PRINT 'Таблица [KURSACH].[Suppliers] удалена';
END
GO

IF OBJECT_ID('[KURSACH].[Categories]', 'U') IS NOT NULL
BEGIN
    DROP TABLE [KURSACH].[Categories];
    PRINT 'Таблица [KURSACH].[Categories] удалена';
END
GO

IF OBJECT_ID('[KURSACH].[Users]', 'U') IS NOT NULL
BEGIN
    DROP TABLE [KURSACH].[Users];
    PRINT 'Таблица [KURSACH].[Users] удалена';
END
GO

PRINT '';
PRINT 'Все таблицы успешно удалены!';
GO


