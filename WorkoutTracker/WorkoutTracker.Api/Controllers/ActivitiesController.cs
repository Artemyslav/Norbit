using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Api.Models;
using WorkoutTracker.Api.Services;

namespace WorkoutTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivitiesController : ControllerBase
{
    private readonly WorkoutDbContext _context;
    public ActivitiesController(WorkoutDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Activity>>> GetAll([FromQuery] DateOnly? date = null)
    {
        var query = _context.Activities.Include(a => a.Exercise).AsQueryable();
        if (date.HasValue) query = query.Where(a => a.ActivityDate == date.Value);
        return await query.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Activity>> Create(Activity activity)
    {
        // 1. Проверка лимита 1440 минут за день
        var totalMinutesToday = await _context.Activities
            .Where(a => a.ActivityDate == activity.ActivityDate)
            .SumAsync(a => (int?)a.Minutes) ?? 0;

        if (totalMinutesToday + activity.Minutes > 1440)
            return BadRequest($"Превышен лимит 1440 минут за день. Доступно: {1440 - totalMinutesToday} мин.");

        // 2. Проверка, что упражнение активно
        var exercise = await _context.Exercises.FindAsync(activity.ExerciseId);
        if (exercise == null || !exercise.IsActive)
            return BadRequest("Упражнение не найдено или неактивно.");

        // 3. Находим минимальный свободный ID
        activity.Id = await IdHelper.GetNextId(_context.Activities, a => a.Id);
        
        // 4. Сохраняем исходное время для стикера
        activity.OriginalMinutes = activity.Minutes;

        _context.Activities.Add(activity);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = activity.Id }, activity);
    }

    /// <summary>
    /// Кнопка "Потрачено". Вычитает минуты из активности и запускает каскад отключения.
    /// </summary>
    [HttpPost("{id}/spend")]
    public async Task<IActionResult> SpendMinutes(int id, [FromBody] SpendRequest request)
    {
        var activity = await _context.Activities
            .Include(a => a.Exercise).ThenInclude(e => e.Program)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity == null) return NotFound();
        if (activity.Minutes == 0) return BadRequest("Активность уже полностью потрачена.");

        bool showWarning = false;
        activity.Minutes -= request.Minutes;

        if (activity.Minutes < 0)
        {
            showWarning = true;
            activity.Minutes = 0;
        }

        // Каскадное отключение, если минуты стали 0
        if (activity.Minutes == 0 && activity.Exercise != null)
        {
            if (activity.Exercise.IsActive)
            {
                activity.Exercise.IsActive = false;

                if (activity.Exercise.Program != null)
                {
                    var allExercisesInProgram = await _context.Exercises
                        .Where(e => e.ProgramId == activity.Exercise.ProgramId)
                        .ToListAsync();

                    if (allExercisesInProgram.All(e => !e.IsActive))
                    {
                        activity.Exercise.Program.IsActive = false;
                    }
                }
            }
        }

        await _context.SaveChangesAsync();

        if (showWarning)
            return Ok(new { message = "Введено больше минут, чем осталось. Время активности стало 0.", activity });
        
        return Ok(activity);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var activity = await _context.Activities.FindAsync(id);
        if (activity == null) return NotFound();
        _context.Activities.Remove(activity);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

public class SpendRequest
{
    public int Minutes { get; set; }
}