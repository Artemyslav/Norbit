namespace WorkoutTracker.Api.DTOs;

/// <summary>
/// DTO для возврата информации об активности с расчетом стикера.
/// </summary>
public class ActivityDto
{
    public int Id { get; set; }
    public int ExerciseId { get; set; }
    public string ExerciseName { get; set; } = string.Empty;
    public DateOnly ActivityDate { get; set; }
    public int Minutes { get; set; }
    public string? Notes { get; set; }
    
    /// <summary>
    /// Цвет стикера: "Yellow" (<30), "Green" (30-90), "Red" (>90).
    /// Рассчитывается на уровне дня.
    /// </summary>
    public string StickerColor { get; set; } = "Green";
}

/// <summary>
/// DTO для создания новой активности.
/// </summary>
public class CreateActivityDto
{
    public int ExerciseId { get; set; }
    public DateOnly ActivityDate { get; set; }
    public int Minutes { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// DTO для сводки по дню (для визуализации стикера).
/// </summary>
public class DaySummaryDto
{
    public DateOnly Date { get; set; }
    public int TotalMinutes { get; set; }
    public string StickerColor { get; set; } = "Green";
}