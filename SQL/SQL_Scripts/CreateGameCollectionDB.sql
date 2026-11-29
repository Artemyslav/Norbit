-- СОЗДАНИЕ ТАБЛИЦ ДЛЯ КОЛЛЕКЦИИ ВИДЕОИГР

-- ТАБЛИЦА 1: Жанры 
CREATE TABLE Genres (
    GenreID INT PRIMARY KEY IDENTITY(1,1),
    GenreName NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(500) NULL
);
GO

-- ТАБЛИЦА 2: Платформы 
CREATE TABLE Platforms (
    PlatformID INT PRIMARY KEY IDENTITY(1,1),
    PlatformName NVARCHAR(50) NOT NULL UNIQUE,
    Manufacturer NVARCHAR(100) NULL,
    ReleaseDate DATE NULL
);
GO

-- ТАБЛИЦА 3: Разработчики 
CREATE TABLE Developers (
    DeveloperID INT PRIMARY KEY IDENTITY(1,1),
    DeveloperName NVARCHAR(100) NOT NULL UNIQUE,
    Country NVARCHAR(50) NULL,
    FoundedYear INT NULL,
    IsActive BIT NOT NULL DEFAULT 1
);
GO

-- ТАБЛИЦА 4: Игры- основная таблица
CREATE TABLE Games (
    GameID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Title NVARCHAR(200) NOT NULL,
    DeveloperID INT NOT NULL,
    ReleaseDate DATETIME NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    Rating DECIMAL(3, 2) NULL,
    IsCompleted BIT NOT NULL DEFAULT 0,
    LastPlayedDate DATETIME NULL,
    Notes NVARCHAR(MAX) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    
    -- Связь 1:N: один разработчик может иметь много игр
    FOREIGN KEY (DeveloperID) REFERENCES Developers(DeveloperID)
);
GO

-- ТАБЛИЦА 5: Связь Игры-Жанры (N:N)
CREATE TABLE GameGenres (
    GameID UNIQUEIDENTIFIER NOT NULL,
    GenreID INT NOT NULL,
    PRIMARY KEY (GameID, GenreID),
    
    FOREIGN KEY (GameID) REFERENCES Games(GameID) ON DELETE CASCADE,
    FOREIGN KEY (GenreID) REFERENCES Genres(GenreID) ON DELETE CASCADE
);
GO

-- ТАБЛИЦА 6: Связь Игры-Платформы (N:N)
CREATE TABLE GamePlatforms (
    GameID UNIQUEIDENTIFIER NOT NULL,
    PlatformID INT NOT NULL,
    PRIMARY KEY (GameID, PlatformID),
    
    FOREIGN KEY (GameID) REFERENCES Games(GameID) ON DELETE CASCADE,
    FOREIGN KEY (PlatformID) REFERENCES Platforms(PlatformID) ON DELETE CASCADE
);
GO

-- Уникальный индекс
CREATE UNIQUE INDEX UX_Games_Title 
ON Games(Title);
GO

GO