namespace GameCollectionApp.Models;

/// <summary>
/// Представляет игровую платформу (PC, PlayStation, Xbox и т.д.).
/// </summary>
public class Platform
{
    /// <summary>
    /// Уникальный идентификатор платформы.
    /// </summary>
    public int PlatformId { get; set; }

    /// <summary>
    /// Название платформы (например, "PC", "PlayStation 5").
    /// </summary>
    public string PlatformName { get; set; } = string.Empty;

    /// <summary>
    /// Производитель платформы.
    /// </summary>
    public string? Manufacturer { get; set; }

    /// <summary>
    /// Дата выпуска платформы.
    /// </summary>
    public DateTime? ReleaseDate { get; set; }
}