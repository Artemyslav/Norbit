namespace WorkoutTracker.Api.Models;

/// <summary>
/// Тренировочная программа.
/// </summary>
public class TrainingProgram
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    

    // Навигация
    public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
}