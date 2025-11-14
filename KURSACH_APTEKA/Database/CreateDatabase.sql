-- =============================================
-- Скрипт создания базы данных для системы "Интернет-аптека"
-- =============================================

-- Проверка существования базы данных
-- Если база не существует, создайте её вручную или выполните с правами администратора
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'KURSACH_APTEKA_DB')
BEGIN
    PRINT 'База данных KURSACH_APTEKA_DB не существует!';
    PRINT 'Пожалуйста, создайте базу данных вручную или выполните этот скрипт с правами администратора.';
    PRINT 'Для создания базы данных выполните: CREATE DATABASE KURSACH_APTEKA_DB;';
    RETURN;
END
GO

USE KURSACH_APTEKA_DB;
GO

-- Создание схемы KURSACH (если не существует)
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'KURSACH')
BEGIN
    EXEC('CREATE SCHEMA [KURSACH]');
END
GO

-- =============================================
-- Удаление существующих таблиц (в правильном порядке)
-- =============================================

-- Удаление зависимых таблиц сначала
IF OBJECT_ID('[KURSACH].[StockMovements]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[StockMovements];
GO

IF OBJECT_ID('[KURSACH].[OrderItems]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[OrderItems];
GO

IF OBJECT_ID('[KURSACH].[Orders]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[Orders];
GO

IF OBJECT_ID('[KURSACH].[Products]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[Products];
GO

IF OBJECT_ID('[KURSACH].[Customers]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[Customers];
GO

IF OBJECT_ID('[KURSACH].[Suppliers]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[Suppliers];
GO

IF OBJECT_ID('[KURSACH].[Categories]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[Categories];
GO

IF OBJECT_ID('[KURSACH].[Users]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[Users];
GO

-- =============================================
-- Таблица: Пользователи системы (администраторы и сотрудники)
-- =============================================

CREATE TABLE [KURSACH].[Users] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Login] NVARCHAR(50) NOT NULL UNIQUE,
    [Password] NVARCHAR(255) NOT NULL, -- Хэш пароля
    [Role] NVARCHAR(20) NOT NULL CHECK ([Role] IN ('Администратор', 'Сотрудник')),
    [FullName] NVARCHAR(100) NOT NULL,
    [Phone] NVARCHAR(20) NULL,
    [Email] NVARCHAR(100) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
    [LastLoginDate] DATETIME NULL
);
GO

-- =============================================
-- Таблица: Категории товаров
-- =============================================
IF OBJECT_ID('[KURSACH].[Categories]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[Categories];
GO

CREATE TABLE [KURSACH].[Categories] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100) NOT NULL UNIQUE,
    [Description] NVARCHAR(500) NULL
);
GO

-- =============================================
-- Таблица: Поставщики
-- =============================================
IF OBJECT_ID('[KURSACH].[Suppliers]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[Suppliers];
GO

CREATE TABLE [KURSACH].[Suppliers] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(200) NOT NULL,
    [ContactPerson] NVARCHAR(100) NULL,
    [Phone] NVARCHAR(20) NULL,
    [Email] NVARCHAR(100) NULL,
    [Address] NVARCHAR(500) NULL,
    [INN] NVARCHAR(20) NULL, -- ИНН поставщика
    [IsActive] BIT NOT NULL DEFAULT 1
);
GO

-- =============================================
-- Таблица: Товары/Лекарства
-- =============================================
IF OBJECT_ID('[KURSACH].[Products]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[Products];
GO

CREATE TABLE [KURSACH].[Products] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [CategoryId] INT NOT NULL,
    [SupplierId] INT NULL,
    [Price] DECIMAL(18,2) NOT NULL CHECK ([Price] >= 0),
    [Quantity] INT NOT NULL DEFAULT 0 CHECK ([Quantity] >= 0),
    [Unit] NVARCHAR(20) NOT NULL DEFAULT N'шт.', -- Единица измерения (шт., упак., фл. и т.д.)
    [ExpiryDate] DATE NULL, -- Срок годности (если указан для конкретной партии)
    [RequiresPrescription] BIT NOT NULL DEFAULT 0, -- Требуется ли рецепт
    [Manufacturer] NVARCHAR(200) NULL, -- Производитель
    [Barcode] NVARCHAR(50) NULL UNIQUE, -- Штрих-код
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
    [UpdatedDate] DATETIME NULL,
    FOREIGN KEY ([CategoryId]) REFERENCES [KURSACH].[Categories]([Id]),
    FOREIGN KEY ([SupplierId]) REFERENCES [KURSACH].[Suppliers]([Id])
);
GO

-- =============================================
-- Таблица: Клиенты
-- =============================================
IF OBJECT_ID('[KURSACH].[Customers]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[Customers];
GO

CREATE TABLE [KURSACH].[Customers] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [FullName] NVARCHAR(100) NOT NULL,
    [Phone] NVARCHAR(20) NOT NULL,
    [Email] NVARCHAR(100) NULL,
    [Address] NVARCHAR(500) NULL,
    [DateOfBirth] DATE NULL,
    [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- =============================================
-- Таблица: Заказы
-- =============================================
IF OBJECT_ID('[KURSACH].[Orders]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[Orders];
GO

CREATE TABLE [KURSACH].[Orders] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [CustomerId] INT NOT NULL,
    [EmployeeId] INT NOT NULL, -- Кто оформил заказ
    [OrderDate] DATETIME NOT NULL DEFAULT GETDATE(),
    [Status] NVARCHAR(20) NOT NULL DEFAULT N'Новый' CHECK ([Status] IN ('Новый', 'В обработке', 'Выполнен', 'Отменен')),
    [TotalAmount] DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK ([TotalAmount] >= 0),
    [DeliveryAddress] NVARCHAR(500) NULL,
    [DeliveryDate] DATETIME NULL,
    [Notes] NVARCHAR(1000) NULL,
    FOREIGN KEY ([CustomerId]) REFERENCES [KURSACH].[Customers]([Id]),
    FOREIGN KEY ([EmployeeId]) REFERENCES [KURSACH].[Users]([Id])
);
GO

-- =============================================
-- Таблица: Позиции заказа
-- =============================================
IF OBJECT_ID('[KURSACH].[OrderItems]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[OrderItems];
GO

CREATE TABLE [KURSACH].[OrderItems] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [OrderId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [Quantity] INT NOT NULL CHECK ([Quantity] > 0),
    [Price] DECIMAL(18,2) NOT NULL CHECK ([Price] >= 0), -- Цена на момент заказа
    [Subtotal] DECIMAL(18,2) NOT NULL CHECK ([Subtotal] >= 0), -- Количество * Цена
    FOREIGN KEY ([OrderId]) REFERENCES [KURSACH].[Orders]([Id]) ON DELETE CASCADE,
    FOREIGN KEY ([ProductId]) REFERENCES [KURSACH].[Products]([Id])
);
GO

-- =============================================
-- Таблица: Движения товара на складе
-- =============================================
IF OBJECT_ID('[KURSACH].[StockMovements]', 'U') IS NOT NULL
    DROP TABLE [KURSACH].[StockMovements];
GO

CREATE TABLE [KURSACH].[StockMovements] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [ProductId] INT NOT NULL,
    [MovementType] NVARCHAR(20) NOT NULL CHECK ([MovementType] IN ('Приход', 'Расход', 'Возврат', 'Списание')),
    [Quantity] INT NOT NULL,
    [MovementDate] DATETIME NOT NULL DEFAULT GETDATE(),
    [UserId] INT NOT NULL, -- Кто выполнил операцию
    [OrderId] INT NULL, -- Связь с заказом (если движение связано с заказом)
    [Notes] NVARCHAR(500) NULL,
    FOREIGN KEY ([ProductId]) REFERENCES [KURSACH].[Products]([Id]),
    FOREIGN KEY ([UserId]) REFERENCES [KURSACH].[Users]([Id]),
    FOREIGN KEY ([OrderId]) REFERENCES [KURSACH].[Orders]([Id])
);
GO

-- =============================================
-- Создание индексов для оптимизации запросов
-- =============================================

-- Индексы для таблицы Users
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Users_Login' AND object_id = OBJECT_ID('[KURSACH].[Users]'))
    CREATE INDEX IX_Users_Login ON [KURSACH].[Users]([Login]);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Users_Role' AND object_id = OBJECT_ID('[KURSACH].[Users]'))
    CREATE INDEX IX_Users_Role ON [KURSACH].[Users]([Role]);
GO

-- Индексы для таблицы Products
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_CategoryId' AND object_id = OBJECT_ID('[KURSACH].[Products]'))
    CREATE INDEX IX_Products_CategoryId ON [KURSACH].[Products]([CategoryId]);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_SupplierId' AND object_id = OBJECT_ID('[KURSACH].[Products]'))
    CREATE INDEX IX_Products_SupplierId ON [KURSACH].[Products]([SupplierId]);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_IsActive' AND object_id = OBJECT_ID('[KURSACH].[Products]'))
    CREATE INDEX IX_Products_IsActive ON [KURSACH].[Products]([IsActive]);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_Name' AND object_id = OBJECT_ID('[KURSACH].[Products]'))
    CREATE INDEX IX_Products_Name ON [KURSACH].[Products]([Name]);
GO

-- Индексы для таблицы Orders
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Orders_CustomerId' AND object_id = OBJECT_ID('[KURSACH].[Orders]'))
    CREATE INDEX IX_Orders_CustomerId ON [KURSACH].[Orders]([CustomerId]);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Orders_EmployeeId' AND object_id = OBJECT_ID('[KURSACH].[Orders]'))
    CREATE INDEX IX_Orders_EmployeeId ON [KURSACH].[Orders]([EmployeeId]);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Orders_Status' AND object_id = OBJECT_ID('[KURSACH].[Orders]'))
    CREATE INDEX IX_Orders_Status ON [KURSACH].[Orders]([Status]);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Orders_OrderDate' AND object_id = OBJECT_ID('[KURSACH].[Orders]'))
    CREATE INDEX IX_Orders_OrderDate ON [KURSACH].[Orders]([OrderDate]);
GO

-- Индексы для таблицы OrderItems
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_OrderItems_OrderId' AND object_id = OBJECT_ID('[KURSACH].[OrderItems]'))
    CREATE INDEX IX_OrderItems_OrderId ON [KURSACH].[OrderItems]([OrderId]);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_OrderItems_ProductId' AND object_id = OBJECT_ID('[KURSACH].[OrderItems]'))
    CREATE INDEX IX_OrderItems_ProductId ON [KURSACH].[OrderItems]([ProductId]);
GO

-- Индексы для таблицы StockMovements
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_StockMovements_ProductId' AND object_id = OBJECT_ID('[KURSACH].[StockMovements]'))
    CREATE INDEX IX_StockMovements_ProductId ON [KURSACH].[StockMovements]([ProductId]);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_StockMovements_MovementDate' AND object_id = OBJECT_ID('[KURSACH].[StockMovements]'))
    CREATE INDEX IX_StockMovements_MovementDate ON [KURSACH].[StockMovements]([MovementDate]);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_StockMovements_UserId' AND object_id = OBJECT_ID('[KURSACH].[StockMovements]'))
    CREATE INDEX IX_StockMovements_UserId ON [KURSACH].[StockMovements]([UserId]);
GO

-- =============================================
-- Вставка начальных данных
-- =============================================

-- Вставка администратора по умолчанию (только если не существует)
-- Пароль: admin123 (в реальном проекте должен быть хэш)
IF NOT EXISTS (SELECT * FROM [KURSACH].[Users] WHERE [Login] = N'admin')
BEGIN
    INSERT INTO [KURSACH].[Users] ([Login], [Password], [Role], [FullName], [Phone], [Email], [IsActive])
    VALUES (N'admin', N'admin123', N'Администратор', N'Администратор системы', N'+7 (999) 123-45-67', N'admin@apteka.ru', 1);
    PRINT 'Добавлен администратор: admin / admin123';
END
ELSE
    PRINT 'Администратор уже существует';
GO

IF NOT EXISTS (SELECT * FROM [KURSACH].[Users] WHERE [Login] = N'sotrudnik1')
BEGIN
    INSERT INTO [KURSACH].[Users] ([Login], [Password], [Role], [FullName], [Phone], [Email], [IsActive])
    VALUES (N'sotrudnik1', N'sotrudnik123', N'Сотрудник', N'Иванов Иван Иванович', N'+7 (999) 234-56-78', N'sotrudnik1@apteka.ru', 1);
    PRINT 'Добавлен сотрудник: sotrudnik1 / sotrudnik123';
END
ELSE
    PRINT 'Сотрудник уже существует';
GO

-- Вставка базовых категорий (только если не существуют)
IF NOT EXISTS (SELECT * FROM [KURSACH].[Categories] WHERE [Name] = N'Антибиотики')
    INSERT INTO [KURSACH].[Categories] ([Name], [Description]) VALUES (N'Антибиотики', N'Антибактериальные препараты');
GO

IF NOT EXISTS (SELECT * FROM [KURSACH].[Categories] WHERE [Name] = N'Обезболивающие')
    INSERT INTO [KURSACH].[Categories] ([Name], [Description]) VALUES (N'Обезболивающие', N'Препараты для снятия боли');
GO

IF NOT EXISTS (SELECT * FROM [KURSACH].[Categories] WHERE [Name] = N'Витамины')
    INSERT INTO [KURSACH].[Categories] ([Name], [Description]) VALUES (N'Витамины', N'Витаминные комплексы и БАДы');
GO

IF NOT EXISTS (SELECT * FROM [KURSACH].[Categories] WHERE [Name] = N'Сердечно-сосудистые')
    INSERT INTO [KURSACH].[Categories] ([Name], [Description]) VALUES (N'Сердечно-сосудистые', N'Препараты для лечения сердечно-сосудистых заболеваний');
GO

IF NOT EXISTS (SELECT * FROM [KURSACH].[Categories] WHERE [Name] = N'Желудочно-кишечные')
    INSERT INTO [KURSACH].[Categories] ([Name], [Description]) VALUES (N'Желудочно-кишечные', N'Препараты для лечения ЖКТ');
GO

IF NOT EXISTS (SELECT * FROM [KURSACH].[Categories] WHERE [Name] = N'Противовирусные')
    INSERT INTO [KURSACH].[Categories] ([Name], [Description]) VALUES (N'Противовирусные', N'Противовирусные препараты');
GO

IF NOT EXISTS (SELECT * FROM [KURSACH].[Categories] WHERE [Name] = N'Наружного применения')
    INSERT INTO [KURSACH].[Categories] ([Name], [Description]) VALUES (N'Наружного применения', N'Мази, кремы, гели');
GO

IF NOT EXISTS (SELECT * FROM [KURSACH].[Categories] WHERE [Name] = N'Прочее')
    INSERT INTO [KURSACH].[Categories] ([Name], [Description]) VALUES (N'Прочее', N'Прочие лекарственные препараты');
GO

-- Вставка тестового поставщика (только если не существует)
IF NOT EXISTS (SELECT * FROM [KURSACH].[Suppliers] WHERE [Name] = N'ООО "Фармацевтическая компания"')
BEGIN
    INSERT INTO [KURSACH].[Suppliers] ([Name], [ContactPerson], [Phone], [Email], [Address], [INN], [IsActive])
    VALUES (N'ООО "Фармацевтическая компания"', N'Петров Петр Петрович', N'+7 (495) 123-45-67', N'supplier@pharm.ru', N'г. Москва, ул. Лекарственная, д. 1', N'1234567890', 1);
    PRINT 'Добавлен тестовый поставщик';
END
ELSE
    PRINT 'Тестовый поставщик уже существует';
GO

PRINT 'База данных успешно создана!';
PRINT 'Созданы таблицы:';
PRINT '  - [KURSACH].[Users] - Пользователи системы';
PRINT '  - [KURSACH].[Categories] - Категории товаров';
PRINT '  - [KURSACH].[Suppliers] - Поставщики';
PRINT '  - [KURSACH].[Products] - Товары/Лекарства';
PRINT '  - [KURSACH].[Customers] - Клиенты';
PRINT '  - [KURSACH].[Orders] - Заказы';
PRINT '  - [KURSACH].[OrderItems] - Позиции заказа';
PRINT '  - [KURSACH].[StockMovements] - Движения товара на складе';
PRINT '';
PRINT 'Добавлены тестовые данные:';
PRINT '  - Администратор: login=admin, password=admin123';
PRINT '  - Сотрудник: login=sotrudnik1, password=sotrudnik123';
PRINT '  - 8 категорий товаров';
PRINT '  - 1 тестовый поставщик';
GO

