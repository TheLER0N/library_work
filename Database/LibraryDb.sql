-- LibraryDb: схема + демо-данные. Запускать в SSMS, sqlcmd или запросе VS.
IF DB_ID(N'LibraryDb') IS NULL
    CREATE DATABASE LibraryDb;
GO
USE LibraryDb;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    Id INT IDENTITY PRIMARY KEY,
    Login NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(128) NOT NULL,
    Salt NVARCHAR(64) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin','Reader')),
    FullName NVARCHAR(150) NOT NULL,
    Phone NVARCHAR(30) NULL,
    Email NVARCHAR(100) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

IF OBJECT_ID(N'dbo.Genres', N'U') IS NULL
CREATE TABLE dbo.Genres (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(80) NOT NULL UNIQUE
);

IF OBJECT_ID(N'dbo.Authors', N'U') IS NULL
CREATE TABLE dbo.Authors (
    Id INT IDENTITY PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Bio NVARCHAR(MAX) NULL
);

IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
CREATE TABLE dbo.Books (
    Id INT IDENTITY PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    AuthorId INT NOT NULL FOREIGN KEY REFERENCES dbo.Authors(Id),
    GenreId INT NOT NULL FOREIGN KEY REFERENCES dbo.Genres(Id),
    PublishYear INT NULL,
    ISBN NVARCHAR(20) NULL,
    Description NVARCHAR(MAX) NULL,
    CoverPath NVARCHAR(300) NULL,
    TotalCopies INT NOT NULL DEFAULT 1,
    AvailableCopies INT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_Copies CHECK (AvailableCopies >= 0 AND AvailableCopies <= TotalCopies)
);

IF OBJECT_ID(N'dbo.Loans', N'U') IS NULL
CREATE TABLE dbo.Loans (
    Id INT IDENTITY PRIMARY KEY,
    BookId INT NOT NULL FOREIGN KEY REFERENCES dbo.Books(Id),
    UserId INT NOT NULL FOREIGN KEY REFERENCES dbo.Users(Id),
    LoanDate DATETIME NOT NULL DEFAULT GETDATE(),
    DueDate DATETIME NOT NULL,
    ReturnDate DATETIME NULL,
    -- "Просрочена" приложением не пишется: просрочка вычисляется на лету.
    Status NVARCHAR(20) NOT NULL DEFAULT N'Выдана'
        CHECK (Status IN (N'Выдана', N'Возвращена', N'Просрочена'))
);
GO

-- Seed: только если таблицы пустые (защита от дублей при повторном запуске).
IF NOT EXISTS (SELECT 1 FROM dbo.Genres)
INSERT INTO dbo.Genres(Name)
VALUES (N'Фантастика'), (N'Роман'), (N'Детектив'), (N'Учебная');

IF NOT EXISTS (SELECT 1 FROM dbo.Authors)
INSERT INTO dbo.Authors(FullName, Bio)
VALUES (N'Лев Толстой', N'Русский писатель, 1828–1910.'),
       (N'Достоевский Ф.М.', N'Русский писатель, 1821–1881.'),
       (N'Братья Стругацкие', N'Советские писатели-фантасты.');

IF NOT EXISTS (SELECT 1 FROM dbo.Books)
INSERT INTO dbo.Books(Title, AuthorId, GenreId, PublishYear, ISBN, Description, TotalCopies, AvailableCopies)
VALUES
(N'Война и мир',
 (SELECT Id FROM dbo.Authors WHERE FullName = N'Лев Толстой'),
 (SELECT Id FROM dbo.Genres WHERE Name = N'Роман'),
 1869, N'978-5-389-06259-4', N'Роман-эпопея о русском обществе в эпоху наполеоновских войн.', 3, 3),
(N'Преступление и наказание',
 (SELECT Id FROM dbo.Authors WHERE FullName = N'Достоевский Ф.М.'),
 (SELECT Id FROM dbo.Genres WHERE Name = N'Роман'),
 1866, NULL, N'Психологический роман о студенте Раскольникове.', 2, 2),
(N'Пикник на обочине',
 (SELECT Id FROM dbo.Authors WHERE FullName = N'Братья Стругацкие'),
 (SELECT Id FROM dbo.Genres WHERE Name = N'Фантастика'),
 1972, NULL, N'Повесть о сталкерах и Зоне.', 2, 2),
(N'Трудно быть богом',
 (SELECT Id FROM dbo.Authors WHERE FullName = N'Братья Стругацкие'),
 (SELECT Id FROM dbo.Genres WHERE Name = N'Фантастика'),
 1964, NULL, N'Фантастическая повесть о наблюдателе с Земли на чужой планете.', 1, 1);
GO