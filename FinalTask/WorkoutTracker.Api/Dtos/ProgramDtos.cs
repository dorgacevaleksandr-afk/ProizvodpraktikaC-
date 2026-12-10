using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Api.Dtos;

/// <summary>
/// программа для отдачи клиенту
/// </summary>
public record ProgramDto(int Id, string Name, string Type, bool IsActive);

/// <summary>
/// данные для создания программы
/// </summary>
public class CreateProgramDto
{
    /// <summary>
    /// название программы
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// тип программы
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// активна ли программа
    /// </summary>
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// данные для обновления программы
/// </summary>
public class UpdateProgramDto : CreateProgramDto
{
}