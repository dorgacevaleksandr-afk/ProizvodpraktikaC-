using Microsoft.AspNetCore.Mvc;
using WorkoutTracker.Api.Dtos;
using WorkoutTracker.Api.Services;

namespace WorkoutTracker.Api.Controllers;

/// <summary>
/// работа с фактами тренировок
/// </summary>
[ApiController]
[Route("api/activities")]
public class ActivitiesController(ActivityService service) : ControllerBase
{
    /// <summary>
    /// все активности за все время
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ActivityDto>>> GetAll()
    {
        return Ok(await service.GetAllAsync());
    }

    /// <summary>
    /// активности за конкретный день
    /// </summary>
    [HttpGet("by-date")]
    public async Task<ActionResult<List<ActivityDto>>> GetByDate([FromQuery] DateOnly date)
    {
        return Ok(await service.GetByDateAsync(date));
    }

    /// <summary>
    /// активности за месяц
    /// </summary>
    [HttpGet("by-month")]
    public async Task<ActionResult<List<ActivityDto>>> GetByMonth([FromQuery] int year, [FromQuery] int month)
    {
        if (month is < 1 or > 12)
        {
            return BadRequest("месяц должен быть от 1 до 12");
        }

        return Ok(await service.GetByMonthAsync(year, month));
    }

    /// <summary>
    /// сводка за день: сумма минут и цвет стикера
    /// </summary>
    [HttpGet("daily-summary")]
    public async Task<ActionResult<object>> GetDailySummary([FromQuery] DateOnly date)
    {
        var items = await service.GetByDateAsync(date);
        var total = items.Sum(a => a.Minutes);

        // меньше 30 минут желтый, 30-90 зеленый, больше 90 красный
        string sticker = total switch
        {
            < 30 => "yellow",
            <= 90 => "green",
            _ => "red"
        };

        return Ok(new { date, totalMinutes = total, sticker });
    }

    /// <summary>
    /// получить активность по id
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ActivityDto>> GetById(int id)
    {
        var item = await service.GetByIdAsync(id);

        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    /// <summary>
    /// создать активность
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ActivityDto>> Create(CreateActivityDto dto)
    {
        var (result, error) = await service.CreateAsync(dto);

        if (error is not null)
        {
            return BadRequest(error);
        }

        return CreatedAtAction(nameof(GetById), new { id = result!.Id }, result);
    }

    /// <summary>
    /// обновить активность
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ActivityDto>> Update(int id, UpdateActivityDto dto)
    {
        var (result, error) = await service.UpdateAsync(id, dto);

        if (error is not null)
        {
            return BadRequest(error);
        }

        return Ok(result);
    }

    /// <summary>
    /// удалить активность
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await service.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}