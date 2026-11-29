USE GameCollection;
GO


-- 1. Выборка с фидьтрацией и сортировкой

SELECT Title, Price, Rating, LastPlayedDate
FROM Games
WHERE IsCompleted = 1 AND Rating > 9.0
ORDER BY Rating DESC;
GO


-- 2. Обновление данных

UPDATE Games
SET Rating = 9.20, Notes = 'Обновлено после патча 2.1'
WHERE Title = 'Cyberpunk 2077';
GO

-- Проверка
SELECT Title, Rating, Notes FROM Games WHERE Title = 'Cyberpunk 2077';
GO


-- 3. Удаление данных

-- Добавим тестовую игру
INSERT INTO Games (Title, DeveloperID, ReleaseDate, Price, Rating, IsCompleted)
VALUES ('Test Game To Delete', 5, '2020-01-01T00:00:00', 9.99, 5.00, 0);
GO

-- Удаляем её
DELETE FROM Games WHERE Title = 'Test Game To Delete';
GO


-- 4. Выборка с группировкой

SELECT g.GenreName, COUNT(gg.GameID) AS GameCount
FROM Genres g
LEFT JOIN GameGenres gg ON g.GenreID = gg.GenreID
GROUP BY g.GenreName
ORDER BY GameCount DESC;
GO


-- 5. Внутреннее соединение (INNER JOIN)

SELECT 
    gm.Title AS GameTitle,
    d.DeveloperName,
    g.GenreName,
    gm.Price,
    gm.Rating
FROM Games gm
INNER JOIN Developers d ON gm.DeveloperID = d.DeveloperID
INNER JOIN GameGenres gg ON gm.GameID = gg.GameID
INNER JOIN Genres g ON gg.GenreID = g.GenreID
ORDER BY gm.Rating DESC;
GO


-- 6. Левое соединение (LEFT JOIN)

SELECT 
    gm.Title AS GameTitle,
    p.PlatformName
FROM Games gm
LEFT JOIN GamePlatforms gp ON gm.GameID = gp.GameID
LEFT JOIN Platforms p ON gp.PlatformID = p.PlatformID
ORDER BY gm.Title;
GO


-- 7. Правое соединение (RIGHT JOIN)
SELECT 
    g.GenreName,
    gm.Title AS GameTitle
FROM Games gm
RIGHT JOIN GameGenres gg ON gm.GameID = gg.GameID
RIGHT JOIN Genres g ON gg.GenreID = g.GenreID
ORDER BY g.GenreName;
GO


-- 8. Пересечение (INTERSECT)
SELECT gm.Title
FROM Games gm
INNER JOIN GamePlatforms gp1 ON gm.GameID = gp1.GameID
INNER JOIN Platforms p1 ON gp1.PlatformID = p1.PlatformID AND p1.PlatformName = 'PC'
INTERSECT
SELECT gm.Title
FROM Games gm
INNER JOIN GamePlatforms gp2 ON gm.GameID = gp2.GameID
INNER JOIN Platforms p2 ON gp2.PlatformID = p2.PlatformID AND p2.PlatformName = 'PlayStation 5';
GO


-- 9. Агрегатные ф-ии
SELECT 
    COUNT(*) AS TotalGames,
    AVG(Price) AS AveragePrice,
    AVG(Rating) AS AverageRating,
    SUM(CASE WHEN IsCompleted = 1 THEN 1 ELSE 0 END) AS CompletedGames,
    MIN(Price) AS MinPrice,
    MAX(Price) AS MaxPrice
FROM Games;
GO