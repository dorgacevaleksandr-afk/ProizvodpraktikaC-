using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Xml;
using HttpPractice.Models;
using HttpPractice.Services;

namespace HttpPractice;

public class Program
{
    // Дата, на которую берем курсы, если ее не передали.
    private static readonly DateOnly s_defaultDate =
        new(2025, 1, 14);

    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Без этой строчки .NET не знает windows-1251.
        Encoding.RegisterProvider(
            CodePagesEncodingProvider.Instance);

        var date = ReadDate(args);

        // Один HttpClient на всю программу, так правильнее.
        using var httpClient = new HttpClient();
        httpClient.Timeout = TimeSpan.FromSeconds(30);

        var currencyService = new CurrencyService(httpClient);
        var userService = new UserService(httpClient);

        // Каждое задание запускаем отдельно, чтобы если одно
        // упадет, второе все равно выполнилось.
        await RunSafeAsync(
            "Задание 1: курсы валют ЦБ",
            () => ShowRatesAsync(currencyService, date));

        await RunSafeAsync(
            "Задание 2: создаем пользователей",
            () => CreateUsersAsync(userService));

        await RunSafeAsync(
            "Задание 2: список пользователей",
            () => ShowUsersAsync(userService));
    }

    // Берем дату из аргумента, а если ее нет, то берем
    // дату по умолчанию.
    private static DateOnly ReadDate(string[] args)
    {
        if (args.Length == 0)
        {
            return s_defaultDate;
        }

        var isParsed = DateOnly.TryParseExact(
            args[0],
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var date);

        if (isParsed)
        {
            return date;
        }

        var usage = """
            Дата не похожа на нужный формат, беру 14/01/2025.
            Запускать надо так: dotnet run -- 14/01/2025
            """;
        Console.WriteLine(usage);

        return s_defaultDate;
    }

    // Запускает задание и ловит типичные ошибки
    // сети и разбора.
    private static async Task RunSafeAsync(
        string title,
        Func<Task> action)
    {
        // Маленькая функция, чтобы заголовки
        // выглядели одинаково.
        Action<string> printTitle = text =>
            Console.WriteLine($"\n===== {text} =====");

        printTitle(title);

        try
        {
            await action();
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode ==
                HttpStatusCode.TooManyRequests)
        {
            // Этот API любит ругаться на частые запросы.
            Console.WriteLine(
                "Слишком много запросов (429). " +
                "Подожди минутку и запусти снова.");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Запрос не удался: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine(
                "Сервер слишком долго не отвечает.");
        }
        catch (XmlException ex)
        {
            Console.WriteLine(
                $"Не получилось прочитать XML: {ex.Message}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine(
                $"Не получилось прочитать JSON: {ex.Message}");
        }
    }

    // Задание 1: GET-запрос и вывод курсов.
    private static async Task ShowRatesAsync(
        CurrencyService service,
        DateOnly date)
    {
        var rates = await service.GetRatesAsync(date);

        Console.WriteLine($"Курсы на {date:dd.MM.yyyy}:");

        foreach (var rate in rates)
        {
            Console.WriteLine(
                $"{rate.CharCode} ({rate.Nominal}) " +
                $"{rate.Name}: " +
                $"{rate.Value:F4} руб.");
        }
    }

    // Задание 2, часть 1: создаем пользователей через POST.
    private static async Task CreateUsersAsync(
        UserService service)
    {
        var newUsers = new List<NewUser>
        {
            new("Ivan", "Petrov", 21),
            new("Anna", "Smirnova", 24),
            new("Oleg", "Sidorov", 22)
        };

        foreach (var newUser in newUsers)
        {
            var created = await service.CreateAsync(newUser);

            Console.WriteLine(
                $"Создан: {created?.FirstName} " +
                $"{created?.LastName}, id = {created?.Id}");
        }
    }

    // Задание 2, часть 2: получаем список через GET.
    private static async Task ShowUsersAsync(UserService service)
    {
        var users = await service.GetAllAsync();

        Console.WriteLine(
            $"Получено пользователей: {users.Count}");

        foreach (var user in users)
        {
            Console.WriteLine(
                $"{user.Id}. {user.FirstName} " +
                $"{user.LastName}, " +
                $"возраст {user.Age}");
        }
    }
}
