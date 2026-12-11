using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Api.Models;

/// <summary>
/// тренировочная программа пользователя
/// </summary>
public class TrainingProgram
{
    public int Id { get; set; }

    /// <summary>
    /// название программы, например "Функциональный тренинг"
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// тип программы: силовая, кардио, растяжка
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// используется ли программа сейчас
    /// </summary>
    public bool IsActive { get; set; } = true;

    public List<Exercise> Exercises { get; set; } = new();
}