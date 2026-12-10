namespace WorkoutTracker.Api.Models;
using System.ComponentModel.DataAnnotations.Schema;

public class Activity
{
    public int Id { get; set; }
    public int ExerciseId { get; set; }
    public DateOnly ActivityDate { get; set; }
    
    /// <summary>
    /// Текущее количество минут (уменьшается при нажатии "Потрачено").
    /// </summary>
    public int Minutes { get; set; }
    
    /// <summary>
    /// Исходное количество минут при создании активности.
    /// Используется для определения цвета стикера.
    /// </summary>
    public int OriginalMinutes { get; set; }
    
    public string? Notes { get; set; }

    public Exercise? Exercise { get; set; }

    /// <summary>
    /// Цвет стикера на основе исходного времени.
    /// </summary>
    [NotMapped]
    public string StickerColor => OriginalMinutes switch
    {
        < 30 => "Yellow",
        <= 90 => "Green",
        _ => "Red"
    };
}