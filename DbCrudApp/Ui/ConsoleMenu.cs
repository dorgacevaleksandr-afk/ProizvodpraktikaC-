using DbCrudApp.Models;
using DbCrudApp.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DbCrudApp.Ui;
public class ConsoleMenu
{
    private readonly IEmployeeRepository _repository;
    private readonly string _title;

    public ConsoleMenu(IEmployeeRepository repository, string title)
    {
        _repository = repository;
        _title = title;
    }

    public async Task RunAsync()
    {
        var isRunning = true;

        while (isRunning)
        {
            PrintMenu();

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        await CreateAsync();
                        break;
                    case "2":
                        await ShowAllAsync();
                        break;
                    case "3":
                        await ShowByIdAsync();
                        break;
                    case "4":
                        await UpdateAsync();
                        break;
                    case "5":
                        await DeleteAsync();
                        break;
                    case "0":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Нет такого пункта, попробуйте ещё раз.");
                        break;
                }
            }
            catch (NpgsqlException ex)
            {
                //  ошибки базы 
                Console.WriteLine($"Ошибка базы данных: {ex.Message}");
            }
            catch (DbUpdateException ex)
            {
                var reason = ex.InnerException?.Message ?? ex.Message;
                Console.WriteLine($"Ошибка при сохранении: {reason}");
            }
        }
    }

    private void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine($"=== Режим: {_title} ===");
        Console.WriteLine("1 - Добавить сотрудника");
        Console.WriteLine("2 - Показать всех");
        Console.WriteLine("3 - Найти по Id");
        Console.WriteLine("4 - Изменить");
        Console.WriteLine("5 - Удалить");
        Console.WriteLine("0 - Выход");
        Console.Write("Ваш выбор: ");
    }

    // Create
    private async Task CreateAsync()
    {
        var employee = new Employee
        {
            FirstName = ReadRequiredString("Имя: "),
            LastName = ReadRequiredString("Фамилия: "),
            Email = ReadRequiredString("Email: "),
            Salary = ReadDecimal("Зарплата: ")
        };

        var newId = await _repository.AddAsync(employee);

        Console.WriteLine($"Готово! Сотрудник добавлен, его Id = {newId}.");
    }

    // Read 
    private async Task ShowAllAsync()
    {
        var employees = await _repository.GetAllAsync();

        if (employees.Count == 0)
        {
            Console.WriteLine("Пока никого нет.");
            return;
        }

        foreach (var employee in employees)
        {
            Console.WriteLine(employee);
        }
    }

    // Read 
    private async Task ShowByIdAsync()
    {
        var id = ReadInt("Введите Id: ");
        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
        {
            Console.WriteLine("Сотрудник с таким Id не найден.");
            return;
        }

        Console.WriteLine(employee);
    }

    // Update.
    private async Task UpdateAsync()
    {
        var id = ReadInt("Введите Id того, кого меняем: ");
        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
        {
            Console.WriteLine("Сотрудник с таким Id не найден.");
            return;
        }

        Console.WriteLine($"Сейчас: {employee}");
        Console.WriteLine("Если поле менять не надо, просто нажмите Enter.");

        employee.FirstName = ReadOptionalString($"Имя ({employee.FirstName}): ", employee.FirstName);
        employee.LastName = ReadOptionalString($"Фамилия ({employee.LastName}): ", employee.LastName);
        employee.Email = ReadOptionalString($"Email ({employee.Email}): ", employee.Email);

        Console.Write($"Зарплата ({employee.Salary}): ");
        var salaryText = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(salaryText) && decimal.TryParse(salaryText, out var newSalary))
        {
            employee.Salary = newSalary;
        }

        var isUpdated = await _repository.UpdateAsync(employee);

        Console.WriteLine(isUpdated ? "Данные обновлены." : "Не удалось обновить, записи уже нет.");
    }

    // Delete
    private async Task DeleteAsync()
    {
        var id = ReadInt("Введите Id для удаления: ");
        var isDeleted = await _repository.DeleteAsync(id);

        Console.WriteLine(isDeleted ? "Сотрудник удалён." : "Сотрудник с таким Id не найден.");
    }

    // Просит ввести строку и не отстаёт, пока не введут что-то непустое
    private static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var text = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(text))
            {
                return text.Trim();
            }

            Console.WriteLine("Поле не может быть пустым.");
        }
    }

    // Если пользователь ничего не ввёл, возвращаем старое значение
    private static string ReadOptionalString(string prompt, string oldValue)
    {
        Console.Write(prompt);
        var text = Console.ReadLine();

        return string.IsNullOrWhiteSpace(text) ? oldValue : text.Trim();
    }

    // Просит ввести целое число, пока не введут правильно
    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out var number))
            {
                return number;
            }

            Console.WriteLine("Нужно ввести целое число.");
        }
    }

    private static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (decimal.TryParse(Console.ReadLine(), out var number))
            {
                return number;
            }

            Console.WriteLine("Нужно ввести число, например 50000 или 50000,50.");
        }
    }
}
