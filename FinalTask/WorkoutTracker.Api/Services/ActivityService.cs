using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Api.Data;
using WorkoutTracker.Api.Dtos;
using WorkoutTracker.Api.Models;

namespace WorkoutTracker.Api.Services;

/// <summary>
/// бизнес-логика по активностям
/// </summary>
public class ActivityService(AppDbContext db)
{
    /// <summary>
    /// создать активность с проверкой суммы минут за день
    /// </summary>
    public async Task<(ActivityDto? Result, string? Error)> CreateAsync(CreateActivityDto dto)
    {
        var exercise = await db.Exercises.FindAsync(dto.ExerciseId);

        if (exercise is null)
        {
            return (null, "упражнение не найдено");
        }

        if (!exercise.IsActive)
        {
            return (null, "нельзя выбрать неактивное упражнение");
        }

        var daySum = await db.Activities
            .Where(a => a.Date == dto.Date)
            .SumAsync(a => a.Minutes);

        // за день суммарно не больше 1440 минут
        if (daySum + dto.Minutes > 1440)
        {
            return (null, "суммарное время за день не может превышать 1440 минут");
        }

        var activity = new Activity
        {
            Date = dto.Date,
            Minutes = dto.Minutes,
            Notes = dto.Notes,
            ExerciseId = dto.ExerciseId
        };

        db.Activities.Add(activity);
        await db.SaveChangesAsync();

        return (await MapAsync(activity.Id), null);
    }

    /// <summary>
    /// обновить активность
    /// </summary>
    public async Task<(ActivityDto? Result, string? Error)> UpdateAsync(int id, UpdateActivityDto dto)
    {
        var activity = await db.Activities
            .Include(a => a.Exercise)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity is null)
        {
            return (null, "активность не найдена");
        }

        var newExercise = await db.Exercises.FindAsync(dto.ExerciseId);

        if (newExercise is null)
        {
            return (null, "упражнение не найдено");
        }

        // если старое упражнение стало неактивным то менять его нельзя
        if (activity.Exercise is { IsActive: false } && activity.ExerciseId != dto.ExerciseId)
        {
            return (null, "упражнение неактивно, изменение упражнения запрещено");
        }

        if (activity.ExerciseId != dto.ExerciseId && !newExercise.IsActive)
        {
            return (null, "нельзя выбрать неактивное упражнение");
        }

        var daySum = await db.Activities
            .Where(a => a.Date == dto.Date && a.Id != id)
            .SumAsync(a => a.Minutes);

        if (daySum + dto.Minutes > 1440)
        {
            return (null, "суммарное время за день не может превышать 1440 минут");
        }

        activity.Date = dto.Date;
        activity.Minutes = dto.Minutes;
        activity.Notes = dto.Notes;
        activity.ExerciseId = dto.ExerciseId;

        await db.SaveChangesAsync();

        return (await MapAsync(activity.Id), null);
    }

    /// <summary>
    /// получить активность по id
    /// </summary>
    public async Task<ActivityDto?> GetByIdAsync(int id)
    {
        return await MapAsync(id);
    }

    /// <summary>
    /// все активности за все время
    /// </summary>
    public async Task<List<ActivityDto>> GetAllAsync()
    {
        return await db.Activities
            .Include(a => a.Exercise)
            .OrderByDescending(a => a.Date)
            .Select(a => new ActivityDto(
                a.Id, a.Date, a.Minutes, a.Notes,
                a.ExerciseId, a.Exercise!.Name, a.Exercise.IsActive))
            .ToListAsync();
    }

    /// <summary>
    /// активности за конкретный день
    /// </summary>
    public async Task<List<ActivityDto>> GetByDateAsync(DateOnly date)
    {
        return await db.Activities
            .Include(a => a.Exercise)
            .Where(a => a.Date == date)
            .Select(a => new ActivityDto(
                a.Id, a.Date, a.Minutes, a.Notes,
                a.ExerciseId, a.Exercise!.Name, a.Exercise.IsActive))
            .ToListAsync();
    }

    /// <summary>
    /// активности за месяц
    /// </summary>
    public async Task<List<ActivityDto>> GetByMonthAsync(int year, int month)
    {
        var start = new DateOnly(year, month, 1);
        var end = start.AddMonths(1);

        return await db.Activities
            .Include(a => a.Exercise)
            .Where(a => a.Date >= start && a.Date < end)
            .OrderBy(a => a.Date)
            .Select(a => new ActivityDto(
                a.Id, a.Date, a.Minutes, a.Notes,
                a.ExerciseId, a.Exercise!.Name, a.Exercise.IsActive))
            .ToListAsync();
    }

    /// <summary>
    /// удалить активность
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        var activity = await db.Activities.FindAsync(id);

        if (activity is null)
        {
            return false;
        }

        db.Activities.Remove(activity);
        await db.SaveChangesAsync();

        return true;
    }

    private async Task<ActivityDto?> MapAsync(int id)
    {
        return await db.Activities
            .Include(a => a.Exercise)
            .Where(a => a.Id == id)
            .Select(a => new ActivityDto(
                a.Id, a.Date, a.Minutes, a.Notes,
                a.ExerciseId, a.Exercise!.Name, a.Exercise.IsActive))
            .FirstOrDefaultAsync();
    }
}