using DbCrudApp.Data;
using DbCrudApp.Repositories;
using DbCrudApp.Ui;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace DbCrudApp;

public class Program
{
    public static async Task Main()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Console.WriteLine("В appsettings.json нет строки подключения DefaultConnection.");
            return;
        }

        try
        {
            var initializer = new DatabaseInitializer(connectionString);
            await initializer.InitializeAsync();
        }
        catch (NpgsqlException ex)
        {
            Console.WriteLine($"Не получилось подключиться к базе: {ex.Message}");
            Console.WriteLine("Проверьте в appsettings.json адрес сервера, имя базы, логин и пароль.");
            return;
        }

        Console.WriteLine("Выберите, как работать с базой:");
        Console.WriteLine("1 - ADO.NET");
        Console.WriteLine("2 - Entity Framework");
        Console.Write("Ваш выбор: ");

        var mode = Console.ReadLine();

        IEmployeeRepository repository;
        string title;

        if (mode == "1")
        {
            repository = new AdoEmployeeRepository(connectionString);
            title = "ADO.NET";
        }
        else if (mode == "2")
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            repository = new EfEmployeeRepository(options);
            title = "Entity Framework";
        }
        else
        {
            Console.WriteLine("Нужно было ввести 1 или 2. Выходим.");
            return;
        }

        var menu = new ConsoleMenu(repository, title);
        await menu.RunAsync();

        Console.WriteLine("Пока!");
    }
}
