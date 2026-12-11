using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Api.Data;
using WorkoutTracker.Api.Dtos;
using WorkoutTracker.Api.Models;

namespace WorkoutTracker.Api.Controllers;

/// <summary>
/// работа с тренировочными программами
/// </summary>
[ApiController]
[Route("api/programs")]
public class ProgramsController(AppDbContext db) : ControllerBase
{
    /// <summary>
    /// получить все программы
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ProgramDto>>> GetAll()
    {
        var items = await db.Programs
            .Select(p => new ProgramDto(p.Id, p.Name, p.Type, p.IsActive))
            .ToListAsync();

        return Ok(items);
    }

    /// <summary>
    /// получить программу по id
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProgramDto>> GetById(int id)
    {
        var program = await db.Programs.FindAsync(id);

        if (program is null)
        {
            return NotFound();
        }

        return Ok(new ProgramDto(program.Id, program.Name, program.Type, program.IsActive));
    }

    /// <summary>
    /// создать программу
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ProgramDto>> Create(CreateProgramDto dto)
    {
        var program = new TrainingProgram
        {
            Name = dto.Name,
            Type = dto.Type,
            IsActive = dto.IsActive
        };

        db.Programs.Add(program);
        await db.SaveChangesAsync();

        var result = new ProgramDto(program.Id, program.Name, program.Type, program.IsActive);

        return CreatedAtAction(nameof(GetById), new { id = program.Id }, result);
    }

    /// <summary>
    /// обновить программу
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProgramDto>> Update(int id, UpdateProgramDto dto)
    {
        var program = await db.Programs.FindAsync(id);

        if (program is null)
        {
            return NotFound();
        }

        program.Name = dto.Name;
        program.Type = dto.Type;
        program.IsActive = dto.IsActive;

        await db.SaveChangesAsync();

        return Ok(new ProgramDto(program.Id, program.Name, program.Type, program.IsActive));
    }

    /// <summary>
    /// удалить программу вместе с упражнениями
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var program = await db.Programs.FindAsync(id);

        if (program is null)
        {
            return NotFound();
        }

        db.Programs.Remove(program);
        await db.SaveChangesAsync();

        return NoContent();
    }
}