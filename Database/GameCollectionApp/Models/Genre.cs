namespace GameCollectionApp.Models;

/// <summary>
/// Представляет жанр видеоигры.
/// </summary>
public class Genre
{
    /// <summary>
    /// Уникальный идентификатор жанра.
    /// </summary>
    public int GenreId { get; set; }

    /// <summary>
    /// Название жанра (например, "RPG", "Action", "Strategy").
    /// </summary>
    public string GenreName { get; set; } = string.Empty;

    /// <summary>
    /// Описание жанра.
    /// </summary>
    public string? Description { get; set; }
}