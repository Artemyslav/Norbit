using GameCollectionApp.Interfaces;
using GameCollectionApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GameCollectionApp.Repositories.EfCore;

/// <summary>
/// Реализация репозитория игр с использованием Entity Framework Core.
/// Обеспечивает удобство разработки через LINQ и автоматический маппинг.
/// </summary>
public class GameRepositoryEf : IGameRepository
{
    private readonly string _connectionString;

    /// <summary>
    /// Инициализирует репозиторий с указанной строкой подключения.
    /// </summary>
    public GameRepositoryEf(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>
    /// Создаёт новую игру в базе данных.
    /// EF Core автоматически генерирует DisplayId через IDENTITY.
    /// </summary>
    public async Task<Guid> CreateGameAsync(Game game)
    {
        game.GameId = Guid.NewGuid();
        game.CreatedAt = DateTime.Now;

        using var context = new GameCollectionDbContext(_connectionString);
        context.Games.Add(game);
        await context.SaveChangesAsync();

        return game.GameId;
    }

    /// <summary>
    /// Получает все игры из базы данных, отсортированные по DisplayId.
    /// </summary>
    public async Task<IEnumerable<Game>> GetAllGamesAsync()
    {
        using var context = new GameCollectionDbContext(_connectionString);
        return await context.Games
            .OrderBy(g => g.DisplayId)
            .ToListAsync();
    }

    /// <summary>
    /// Получает игру по её системному идентификатору (GUID).
    /// Включает навигационное свойство Developer.
    /// </summary>
    public async Task<Game?> GetGameByIdAsync(Guid id)
    {
        using var context = new GameCollectionDbContext(_connectionString);
        return await context.Games
            .Include(g => g.Developer)
            .FirstOrDefaultAsync(g => g.GameId == id);
    }

    /// <summary>
    /// Получает игру по её отображаемому идентификатору (DisplayId).
    /// Включает навигационное свойство Developer.
    /// </summary>
    public async Task<Game?> GetGameByDisplayIdAsync(int displayId)
    {
        using var context = new GameCollectionDbContext(_connectionString);
        return await context.Games
            .Include(g => g.Developer)
            .FirstOrDefaultAsync(g => g.DisplayId == displayId);
    }

    /// <summary>
    /// Ищет игры по частичному совпадению названия.
    /// </summary>
    public async Task<IEnumerable<Game>> SearchGamesByTitleAsync(string search)
    {
        using var context = new GameCollectionDbContext(_connectionString);
        return await context.Games
            .Where(g => g.Title.Contains(search))
            .OrderBy(g => g.DisplayId)
            .ToListAsync();
    }

    /// <summary>
    /// Получает все игры указанного разработчика.
    /// </summary>
    public async Task<IEnumerable<Game>> GetGamesByDeveloperAsync(int developerId)
    {
        using var context = new GameCollectionDbContext(_connectionString);
        return await context.Games
            .Where(g => g.DeveloperId == developerId)
            .ToListAsync();
    }

    /// <summary>
    /// Обновляет существующую игру в базе данных.
    /// EF Core отслеживает изменения и генерирует UPDATE-запрос автоматически.
    /// </summary>
    public async Task<bool> UpdateGameAsync(Game game)
    {
        using var context = new GameCollectionDbContext(_connectionString);
        var existing = await context.Games.FindAsync(game.GameId);
        if (existing == null) return false;

        // Обновляем только изменяемые поля
        existing.Title = game.Title;
        existing.DeveloperId = game.DeveloperId;
        existing.ReleaseDate = game.ReleaseDate;
        existing.Price = game.Price;
        existing.Rating = game.Rating;
        existing.IsCompleted = game.IsCompleted;
        existing.LastPlayedDate = game.LastPlayedDate;
        existing.Notes = game.Notes;

        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Удаляет игру из базы данных по её GUID.
    /// </summary>
    public async Task<bool> DeleteGameAsync(Guid id)
    {
        using var context = new GameCollectionDbContext(_connectionString);
        var game = await context.Games.FindAsync(id);
        if (game == null) return false;

        context.Games.Remove(game);
        await context.SaveChangesAsync();
        return true;
    }
}