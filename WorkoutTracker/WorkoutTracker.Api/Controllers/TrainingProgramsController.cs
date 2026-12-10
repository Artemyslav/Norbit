using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Api.Models;
using WorkoutTracker.Api.Services;

namespace WorkoutTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingProgramsController : ControllerBase
{
    private readonly WorkoutDbContext _context;
    public TrainingProgramsController(WorkoutDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrainingProgram>>> GetAll() => 
        await _context.TrainingPrograms.Include(p => p.Exercises).ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<TrainingProgram>> GetById(int id)
    {
        var program = await _context.TrainingPrograms.Include(p => p.Exercises).FirstOrDefaultAsync(p => p.Id == id);
        if (program == null) return NotFound();
        return program;
    }

    [HttpPost]
    public async Task<ActionResult<TrainingProgram>> Create(TrainingProgram program)
    {
        if (string.IsNullOrWhiteSpace(program.Name)) return BadRequest("Название обязательно.");
        
        // Находим минимальный свободный ID
        program.Id = await IdHelper.GetNextId(_context.TrainingPrograms, p => p.Id);
        program.IsActive = true;
        
        _context.TrainingPrograms.Add(program);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = program.Id }, program);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TrainingProgram program)
    {
        if (id != program.Id) return BadRequest();
        _context.Entry(program).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var program = await _context.TrainingPrograms.Include(p => p.Exercises).FirstOrDefaultAsync(p => p.Id == id);
        if (program == null) return NotFound();
        _context.Exercises.RemoveRange(program.Exercises);
        _context.TrainingPrograms.Remove(program);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}