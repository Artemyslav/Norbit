using System.Data;
using GameCollectionApp.Interfaces;
using GameCollectionApp.Models;
using Microsoft.Data.SqlClient;

namespace GameCollectionApp.Repositories.AdoNet;

/// <summary>
/// Реализация репозитория игр с использованием ADO.NET.
/// Обеспечивает максимальную производительность за счёт прямого SQL-запроса.
/// Все запросы параметризованы.
/// </summary>
public class GameRepositoryAdo : IGameRepository
{
    private readonly string _connectionString;

    /// <summary>
    /// Инициализирует репозиторий с указанной строкой подключения.
    /// </summary>
    /// <param name="connectionString">Строка подключения к базе данных.</param>
    public GameRepositoryAdo(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>
    /// Создаёт новую игру в базе данных.
    /// DisplayId генерируется автоматически через IDENTITY.
    /// </summary>
    public async Task<Guid> CreateGameAsync(Game game)
    {
        const string sql = @"
            INSERT INTO Games (GameID, Title, DeveloperID, ReleaseDate, Price, Rating, IsCompleted, LastPlayedDate, Notes, CreatedAt)
            VALUES (@GameID, @Title, @DeveloperID, @ReleaseDate, @Price, @Rating, @IsCompleted, @LastPlayedDate, @Notes, @CreatedAt)";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);

        // Генерируем новый GUID для системного идентификатора
        var newId = Guid.NewGuid();
        
        // Параметризация запроса 
        command.Parameters.AddWithValue("@GameID", newId);
        command.Parameters.AddWithValue("@Title", game.Title);
        command.Parameters.AddWithValue("@DeveloperID", game.DeveloperId);
        command.Parameters.AddWithValue("@ReleaseDate", game.ReleaseDate);
        command.Parameters.AddWithValue("@Price", game.Price);
        command.Parameters.AddWithValue("@Rating", (object?)game.Rating ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsCompleted", game.IsCompleted);
        command.Parameters.AddWithValue("@LastPlayedDate", (object?)game.LastPlayedDate ?? DBNull.Value);
        command.Parameters.AddWithValue("@Notes", (object?)game.Notes ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", DateTime.Now);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();

        return newId;
    }

    /// <summary>
    /// Получает все игры из базы данных, отсортированные по DisplayId.
    /// </summary>
    public async Task<IEnumerable<Game>> GetAllGamesAsync()
    {
        const string sql = "SELECT * FROM Games ORDER BY DisplayId ASC";
        var games = new List<Game>();

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            games.Add(MapGame(reader));
        }

        return games;
    }

    /// <summary>
    /// Получает игру по её системному идентификатору (GUID).
    /// </summary>
    public async Task<Game?> GetGameByIdAsync(Guid id)
    {
        const string sql = "SELECT * FROM Games WHERE GameID = @GameID";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@GameID", id);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? MapGame(reader) : null;
    }

    /// <summary>
    /// Получает игру по её отображаемому идентификатору (DisplayId).
    /// </summary>
    public async Task<Game?> GetGameByDisplayIdAsync(int displayId)
    {
        const string sql = "SELECT * FROM Games WHERE DisplayId = @DisplayId";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@DisplayId", SqlDbType.Int).Value = displayId;

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? MapGame(reader) : null;
    }

    /// <summary>
    /// Ищет игры по частичному совпадению названия.
    /// </summary>
    public async Task<IEnumerable<Game>> SearchGamesByTitleAsync(string search)
    {
        const string sql = "SELECT * FROM Games WHERE Title LIKE @Search ORDER BY DisplayId";
        var games = new List<Game>();

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = $"%{search}%";

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            games.Add(MapGame(reader));
        }

        return games;
    }

    /// <summary>
    /// Получает все игры указанного разработчика.
    /// </summary>
    public async Task<IEnumerable<Game>> GetGamesByDeveloperAsync(int developerId)
    {
        const string sql = "SELECT * FROM Games WHERE DeveloperID = @DeveloperID";
        var games = new List<Game>();

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@DeveloperID", developerId);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            games.Add(MapGame(reader));
        }

        return games;
    }

    /// <summary>
    /// Обновляет существующую игру в базе данных.
    /// </summary>
    public async Task<bool> UpdateGameAsync(Game game)
    {
        const string sql = @"
            UPDATE Games 
            SET Title = @Title, DeveloperID = @DeveloperID, ReleaseDate = @ReleaseDate,
                Price = @Price, Rating = @Rating, IsCompleted = @IsCompleted,
                LastPlayedDate = @LastPlayedDate, Notes = @Notes
            WHERE GameID = @GameID";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);

        command.Parameters.AddWithValue("@GameID", game.GameId);
        command.Parameters.AddWithValue("@Title", game.Title);
        command.Parameters.AddWithValue("@DeveloperID", game.DeveloperId);
        command.Parameters.AddWithValue("@ReleaseDate", game.ReleaseDate);
        command.Parameters.AddWithValue("@Price", game.Price);
        command.Parameters.AddWithValue("@Rating", (object?)game.Rating ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsCompleted", game.IsCompleted);
        command.Parameters.AddWithValue("@LastPlayedDate", (object?)game.LastPlayedDate ?? DBNull.Value);
        command.Parameters.AddWithValue("@Notes", (object?)game.Notes ?? DBNull.Value);

        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    /// <summary>
    /// Удаляет игру из базы данных по её GUID.
    /// </summary>
    public async Task<bool> DeleteGameAsync(Guid id)
    {
        const string sql = "DELETE FROM Games WHERE GameID = @GameID";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@GameID", id);

        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    /// <summary>
    /// Маппинг SqlDataReader на объект Game.
    /// Обрабатывает nullable поля (Rating, LastPlayedDate, Notes).
    /// </summary>
    private static Game MapGame(SqlDataReader reader)
    {
        return new Game
        {
            DisplayId = reader.GetInt32(reader.GetOrdinal("DisplayId")),
            GameId = reader.GetGuid(reader.GetOrdinal("GameID")),
            Title = reader.GetString(reader.GetOrdinal("Title")),
            DeveloperId = reader.GetInt32(reader.GetOrdinal("DeveloperID")),
            ReleaseDate = reader.GetDateTime(reader.GetOrdinal("ReleaseDate")),
            Price = reader.GetDecimal(reader.GetOrdinal("Price")),
            // Проверка на DBNull для nullable-полей
            Rating = reader.IsDBNull(reader.GetOrdinal("Rating")) ? null : reader.GetDecimal(reader.GetOrdinal("Rating")),
            IsCompleted = reader.GetBoolean(reader.GetOrdinal("IsCompleted")),
            LastPlayedDate = reader.IsDBNull(reader.GetOrdinal("LastPlayedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("LastPlayedDate")),
            Notes = reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }
}