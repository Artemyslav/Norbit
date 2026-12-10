using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Api.Models;
using WorkoutTracker.Api.Services;

namespace WorkoutTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExercisesController : ControllerBase
{
    private readonly WorkoutDbContext _context;
    public ExercisesController(WorkoutDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Exercise>>> GetAll() => 
        await _context.Exercises.Include(e => e.Program).ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Exercise>> GetById(int id)
    {
        var exercise = await _context.Exercises.Include(e => e.Program).FirstOrDefaultAsync(e => e.Id == id);
        if (exercise == null) return NotFound();
        return exercise;
    }

    [HttpPost]
    public async Task<ActionResult<Exercise>> Create(Exercise exercise)
    {
        var program = await _context.TrainingPrograms.FindAsync(exercise.ProgramId);
        if (program == null) return BadRequest("Программа не существует.");
        if (!program.IsActive) return BadRequest("Нельзя добавить упражнение в неактивную программу.");
        
        // Находим минимальный свободный ID
        exercise.Id = await IdHelper.GetNextId(_context.Exercises, e => e.Id);
        exercise.IsActive = true;
        
        _context.Exercises.Add(exercise);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = exercise.Id }, exercise);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Exercise exercise)
    {
        if (id != exercise.Id) return BadRequest();
        _context.Entry(exercise).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var exercise = await _context.Exercises.FindAsync(id);
        if (exercise == null) return NotFound();
        _context.Exercises.Remove(exercise);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}