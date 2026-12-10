namespace DbCrudApp.Models;
public class Employee
{
    /// <summary>Первичный ключ, его генерирует сама база.</summary>
    public int Id { get; set; }

    /// <summary>Имя сотрудника.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Фамилия сотрудника.</summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>Электронная почта (в базе она уникальная).</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Зарплата</summary>
    public decimal Salary { get; set; }

    public override string ToString()
    {
        return $"[{Id}] {LastName} {FirstName}, {Email}, зарплата: {Salary}";
    }
}
