using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Api.Dtos;

/// <summary>
/// упражнение для отдачи клиенту
/// </summary>
public record ExerciseDto(int Id, string Name, int ProgramId, bool IsActive);

/// <summary>
/// данные для создания упражнения
/// </summary>
public class CreateExerciseDto
{
    /// <summary>
    /// название упражнения
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// id программы
    /// </summary>
    [Required]
    public int ProgramId { get; set; }

    /// <summary>
    /// активно ли упражнение
    /// </summary>
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// данные для обновления упражнения
/// </summary>
public class UpdateExerciseDto : CreateExerciseDto
{
}