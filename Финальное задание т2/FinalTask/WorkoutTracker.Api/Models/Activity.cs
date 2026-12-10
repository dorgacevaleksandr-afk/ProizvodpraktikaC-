using System.ComponentModel.DataAnnotations;
using WorkoutTracker.Api.Models;

namespace WorkoutTracker.Api.Models;

/// <summary>
/// факт выполненной тренировки
/// </summary>
public class Activity
{
    public int Id { get; set; }

    /// <summary>
    /// дата активности без времени
    /// </summary>
    public DateOnly Date { get; set; }

    /// <summary>
    /// сколько минут потрачено, от 1 до 1440
    /// </summary>
    [Range(1, 1440)]
    public int Minutes { get; set; }

    /// <summary>
    /// примечание, например "самочувствие хорошее"
    /// </summary>
    [MaxLength(500)]
    public string? Notes { get; set; }

    public int ExerciseId { get; set; }

    public Exercise? Exercise { get; set; }
}