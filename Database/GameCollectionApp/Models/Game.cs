namespace GameCollectionApp.Models;

/// <summary>
/// Представляет игру в коллекции.
/// </summary>
public class Game
{
    /// <summary>
    /// Уникальный идентификатор для отображения пользователю.
    /// Генерируется автоматически базой данных.
    /// </summary>
    public int DisplayId { get; set; }

    /// <summary>
    /// Системный уникальный идентификатор (GUID).
    /// Используется для внутренних операций и защиты от угадывания ID.
    /// </summary>
    public Guid GameId { get; set; }

    /// <summary>
    /// Название игры.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор разработчика (внешний ключ на таблицу Developers).
    /// </summary>
    public int DeveloperId { get; set; }

    /// <summary>
    /// Дата релиза игры.
    /// </summary>
    public DateTime ReleaseDate { get; set; }

    /// <summary>
    /// Цена игры в рублях
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Рейтинг игры (от 0 до 10). Может быть null, если игра ещё не оценена
    /// </summary>
    public decimal? Rating { get; set; }

    /// <summary>
    /// Флаг прохождения игры пользователем.
    /// </summary>
    public bool IsCompleted { get; set; }

    /// <summary>
    /// Дата и время последнего запуска игры
    /// </summary>
    public DateTime? LastPlayedDate { get; set; }

    /// <summary>
    /// Заметки пользователя об игре.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Дата и время добавления игры в коллекцию.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Навигационное свойство для связи с разработчиком (только для EF Core).
    /// </summary>
    public Developer? Developer { get; set; }
}