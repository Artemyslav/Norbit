namespace WorkoutTracker.Api.Models;

/// <summary>
/// Упражнение в рамках тренировочной программы.
/// </summary>
public class Exercise
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ProgramId { get; set; }
    public bool IsActive { get; set; } = true;


    // Навигация
    public TrainingProgram? Program { get; set; }
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}