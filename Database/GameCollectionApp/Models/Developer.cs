namespace GameCollectionApp.Models;

/// <summary>
/// Представляет разработчика видеоигр.
/// </summary>
public class Developer
{
    /// <summary>
    /// Уникальный идентификатор разработчика.
    /// </summary>
    public int DeveloperId { get; set; }

    /// <summary>
    /// Название компании-разработчика.
    /// </summary>
    public string DeveloperName { get; set; } = string.Empty;

    /// <summary>
    /// Страна, в которой находится разработчик.
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// Год осн-я компании.
    /// </summary>
    public int? FoundedYear { get; set; }

    /// <summary>
    /// Флаг активности разработчика (true- продолжает работать, false- закрыт).
    /// </summary>
    public bool IsActive { get; set; }
}