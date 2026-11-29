USE GameCollection;
GO

-- Жанры
INSERT INTO Genres (GenreName, Description) VALUES
('RPG', 'Ролевые игры с развитием персонажа'),
('Action', 'Динамичные игры с быстрым геймплеем'),
('Strategy', 'Стратегии, требующие планирования'),
('Adventure', 'Приключенческие игры с сюжетом'),
('Shooter', 'Стрелялки от первого или третьего лица');
GO

-- Платформы
INSERT INTO Platforms (PlatformName, Manufacturer, ReleaseDate) VALUES
('PC', 'Various', '1981-08-12'),
('PlayStation 5', 'Sony', '2020-11-12'),
('Xbox Series X', 'Microsoft', '2020-11-10'),
('Nintendo Switch', 'Nintendo', '2017-03-03'),
('Steam Deck', 'Valve', '2022-02-25');
GO

-- Разработчики
INSERT INTO Developers (DeveloperName, Country, FoundedYear, IsActive) VALUES
('CD Projekt Red', 'Poland', 1994, 1),
('Rockstar Games', 'USA', 1998, 1),
('Nintendo EPD', 'Japan', 2015, 1),
('Valve Corporation', 'USA', 1996, 1),
('Atari', 'USA', 1972, 0);
GO

-- Игры 
INSERT INTO Games (Title, DeveloperID, ReleaseDate, Price, Rating, IsCompleted, LastPlayedDate, Notes) VALUES
('The Witcher 3: Wild Hunt', 1, '2015-05-19T00:00:00', 29.99, 9.85, 1, '2026-11-15T22:30:00', 'Пройдена на 100%'),
('Red Dead Redemption 2', 2, '2018-10-26T00:00:00', 59.99, 9.70, 0, '2026-11-20T18:45:00', 'В процессе прохождения'),
('The Legend of Zelda: Breath of the Wild', 3, '2017-03-03T00:00:00', 49.99, 9.90, 1, '2026-10-01T14:20:00', 'Шедевр'),
('Half-Life: Alyx', 4, '2020-03-23T00:00:00', 59.99, 9.50, 0, NULL, 'VR игра, жду гарнитуру'),
('Cyberpunk 2077', 1, '2020-12-10T00:00:00', 39.99, 8.50, 1, '2026-11-25T20:15:00', 'После патчей стала отличной');
GO

-- Связи Игры-Жанры
INSERT INTO GameGenres (GameID, GenreID) SELECT g.GameID, 1 FROM Games g WHERE g.Title = 'The Witcher 3: Wild Hunt';
INSERT INTO GameGenres (GameID, GenreID) SELECT g.GameID, 4 FROM Games g WHERE g.Title = 'The Witcher 3: Wild Hunt';
INSERT INTO GameGenres (GameID, GenreID) SELECT g.GameID, 4 FROM Games g WHERE g.Title = 'Red Dead Redemption 2';
INSERT INTO GameGenres (GameID, GenreID) SELECT g.GameID, 2 FROM Games g WHERE g.Title = 'Red Dead Redemption 2';
INSERT INTO GameGenres (GameID, GenreID) SELECT g.GameID, 1 FROM Games g WHERE g.Title = 'The Legend of Zelda: Breath of the Wild';
INSERT INTO GameGenres (GameID, GenreID) SELECT g.GameID, 4 FROM Games g WHERE g.Title = 'The Legend of Zelda: Breath of the Wild';
INSERT INTO GameGenres (GameID, GenreID) SELECT g.GameID, 2 FROM Games g WHERE g.Title = 'Half-Life: Alyx';
INSERT INTO GameGenres (GameID, GenreID) SELECT g.GameID, 5 FROM Games g WHERE g.Title = 'Half-Life: Alyx';
INSERT INTO GameGenres (GameID, GenreID) SELECT g.GameID, 1 FROM Games g WHERE g.Title = 'Cyberpunk 2077';
INSERT INTO GameGenres (GameID, GenreID) SELECT g.GameID, 2 FROM Games g WHERE g.Title = 'Cyberpunk 2077';
GO

-- Связи Игры-Платформы
INSERT INTO GamePlatforms (GameID, PlatformID) SELECT g.GameID, 1 FROM Games g WHERE g.Title = 'The Witcher 3: Wild Hunt';
INSERT INTO GamePlatforms (GameID, PlatformID) SELECT g.GameID, 2 FROM Games g WHERE g.Title = 'The Witcher 3: Wild Hunt';
INSERT INTO GamePlatforms (GameID, PlatformID) SELECT g.GameID, 1 FROM Games g WHERE g.Title = 'Red Dead Redemption 2';
INSERT INTO GamePlatforms (GameID, PlatformID) SELECT g.GameID, 3 FROM Games g WHERE g.Title = 'Red Dead Redemption 2';
INSERT INTO GamePlatforms (GameID, PlatformID) SELECT g.GameID, 4 FROM Games g WHERE g.Title = 'The Legend of Zelda: Breath of the Wild';
INSERT INTO GamePlatforms (GameID, PlatformID) SELECT g.GameID, 1 FROM Games g WHERE g.Title = 'Half-Life: Alyx';
INSERT INTO GamePlatforms (GameID, PlatformID) SELECT g.GameID, 1 FROM Games g WHERE g.Title = 'Cyberpunk 2077';
INSERT INTO GamePlatforms (GameID, PlatformID) SELECT g.GameID, 2 FROM Games g WHERE g.Title = 'Cyberpunk 2077';
INSERT INTO GamePlatforms (GameID, PlatformID) SELECT g.GameID, 3 FROM Games g WHERE g.Title = 'Cyberpunk 2077';
GO

GO