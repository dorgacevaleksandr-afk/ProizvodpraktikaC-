using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Api.Data;
using WorkoutTracker.Api.Dtos;
using WorkoutTracker.Api.Models;

namespace WorkoutTracker.Api.Controllers;

/// <summary>
/// работа с упражнениями
/// </summary>
[ApiController]
[Route("api/exercises")]
public class ExercisesController(AppDbContext db) : ControllerBase
{
    /// <summary>
    /// получить все упражнения
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ExerciseDto>>> GetAll()
    {
        var items = await db.Exercises
            .Select(e => new ExerciseDto(e.Id, e.Name, e.ProgramId, e.IsActive))
            .ToListAsync();

        return Ok(items);
    }

    /// <summary>
    /// получить упражнение по id
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExerciseDto>> GetById(int id)
    {
        var exercise = await db.Exercises.FindAsync(id);

        if (exercise is null)
        {
            return NotFound();
        }

        return Ok(new ExerciseDto(exercise.Id, exercise.Name, exercise.ProgramId, exercise.IsActive));
    }

    /// <summary>
    /// создать упражнение
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ExerciseDto>> Create(CreateExerciseDto dto)
    {
        var programExists = await db.Programs.AnyAsync(p => p.Id == dto.ProgramId);

        if (!programExists)
        {
            return BadRequest("программа не найдена");
        }

        var exercise = new Exercise
        {
            Name = dto.Name,
            ProgramId = dto.ProgramId,
            IsActive = dto.IsActive
        };

        db.Exercises.Add(exercise);
        await db.SaveChangesAsync();

        var result = new ExerciseDto(exercise.Id, exercise.Name, exercise.ProgramId, exercise.IsActive);

        return CreatedAtAction(nameof(GetById), new { id = exercise.Id }, result);
    }

    /// <summary>
    /// обновить упражнение
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ExerciseDto>> Update(int id, UpdateExerciseDto dto)
    {
        var exercise = await db.Exercises.FindAsync(id);

        if (exercise is null)
        {
            return NotFound();
        }

        var programExists = await db.Programs.AnyAsync(p => p.Id == dto.ProgramId);

        if (!programExists)
        {
            return BadRequest("программа не найдена");
        }

        exercise.Name = dto.Name;
        exercise.ProgramId = dto.ProgramId;
        exercise.IsActive = dto.IsActive;

        await db.SaveChangesAsync();

        return Ok(new ExerciseDto(exercise.Id, exercise.Name, exercise.ProgramId, exercise.IsActive));
    }

    /// <summary>
    /// удалить упражнение
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var exercise = await db.Exercises.FindAsync(id);

        if (exercise is null)
        {
            return NotFound();
        }

        // нельзя удалить упражнение если на него уже есть активности
        var used = await db.Activities.AnyAsync(a => a.ExerciseId == id);

        if (used)
        {
            return BadRequest("нельзя удалить упражнение, по которому есть активности");
        }

        db.Exercises.Remove(exercise);
        await db.SaveChangesAsync();

        return NoContent();
    }
}