using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Api.Models;

/// <summary>
/// упражнение из какой-то программы
/// </summary>
public class Exercise
{
    public int Id { get; set; }

    /// <summary>
    /// название упражнения, например "Приседания со штангой"
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// id программы, к которой относится упражнение
    /// </summary>
    public int ProgramId { get; set; }

    public TrainingProgram? Program { get; set; }

    /// <summary>
    /// активно ли упражнение, можно ли его выбирать
    /// </summary>
    public bool IsActive { get; set; } = true;
}