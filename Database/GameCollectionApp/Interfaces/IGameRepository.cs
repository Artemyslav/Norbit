using GameCollectionApp.Models;

namespace GameCollectionApp.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с играми.
/// Определяет контракт для CRUD-операций независимо от реализации (ADO.NET или EF Core).
/// </summary>
public interface IGameRepository
{
    /// <summary>
    /// Создаёт новую игру в базе данных.
    /// </summary>
    /// <param name="game">Объект игры для создания.</param>
    /// <returns>GUID созданной игры.</returns>
    Task<Guid> CreateGameAsync(Game game);

    /// <summary>
    /// Получает все игры из базы данных, отсортированные по DisplayId.
    /// </summary>
    /// <returns>Коллекция всех игр.</returns>
    Task<IEnumerable<Game>> GetAllGamesAsync();

    /// <summary>
    /// Получает игру по её системному идентификатору (GUID).
    /// </summary>
    /// <param name="id">GUID игры.</param>
    /// <returns>Объект игры или null, если не найдена.</returns>
    Task<Game?> GetGameByIdAsync(Guid id);

    /// <summary>
    /// Получает игру по её отображаемому идентификатору (DisplayId).
    /// </summary>
    /// <param name="displayId">Числовой идентификатор для отображения.</param>
    /// <returns>Объект игры или null, если не найдена.</returns>
    Task<Game?> GetGameByDisplayIdAsync(int displayId);

    /// <summary>
    /// Ищет игры по частичному совпадению названия.
    /// </summary>
    /// <param name="search">Часть названия для поиска.</param>
    /// <returns>Коллекция найденных игр.</returns>
    Task<IEnumerable<Game>> SearchGamesByTitleAsync(string search);

    /// <summary>
    /// Получает все игры указанного разработчика.
    /// </summary>
    /// <param name="developerId">Идентификатор разработчика.</param>
    /// <returns>Коллекция игр разработчика.</returns>
    Task<IEnumerable<Game>> GetGamesByDeveloperAsync(int developerId);

    /// <summary>
    /// Обновляет существующую игру в базе данных.
    /// </summary>
    /// <param name="game">Объект игры с обновлёнными данными.</param>
    /// <returns>true, если обновление успешно; иначе false.</returns>
    Task<bool> UpdateGameAsync(Game game);

    /// <summary>
    /// Удаляет игру из базы данных по её GUID.
    /// </summary>
    /// <param name="id">GUID игры для удаления.</param>
    /// <returns>true, если удаление успешно; иначе false.</returns>
    Task<bool> DeleteGameAsync(Guid id);
}