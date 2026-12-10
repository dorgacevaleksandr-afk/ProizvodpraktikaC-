using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Api.Dtos;

/// <summary>
/// активность для отдачи клиенту
/// </summary>
public record ActivityDto(
    int Id,
    DateOnly Date,
    int Minutes,
    string? Notes,
    int ExerciseId,
    string ExerciseName,
    bool ExerciseIsActive);

/// <summary>
/// данные для создания активности
/// </summary>
public class CreateActivityDto
{
    /// <summary>
    /// дата активности
    /// </summary>
    [Required]
    public DateOnly Date { get; set; }

    /// <summary>
    /// сколько минут
    /// </summary>
    [Range(1, 1440)]
    public int Minutes { get; set; }

    /// <summary>
    /// примечание
    /// </summary>
    [MaxLength(500)]
    public string? Notes { get; set; }

    /// <summary>
    /// id упражнения
    /// </summary>
    [Required]
    public int ExerciseId { get; set; }
}

/// <summary>
/// данные для обновления активности
/// </summary>
public class UpdateActivityDto : CreateActivityDto
{
}