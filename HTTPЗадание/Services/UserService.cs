using System.Net.Http.Json;
using System.Text.Json;
using HttpPractice.Models;

namespace HttpPractice.Services;

/// <summary>
/// Работает с API dummyjson.com: создает пользователей
/// и получает их список.
/// </summary>
public class UserService
{
    private const string BaseUrl = "https://dummyjson.com/users";

    // Настройки JSON одни на всех, поэтому поле статическое.
    private static readonly JsonSerializerOptions
        s_jsonOptions = new()
    {
        // В JSON поля с маленькой буквы (firstName), а у нас
        // в классах с большой. Эта настройка их сопоставляет.
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;

    public UserService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Создает нового пользователя (POST-запрос).
    /// </summary>
    /// <param name="user">Данные нового пользователя.</param>
    /// <returns>Пользователь с id, который дал сервер.</returns>
    public async Task<User?> CreateAsync(NewUser user)
    {
        var url = $"{BaseUrl}/add";

        // Объект превращается в JSON и кладется в тело запроса.
        using var response = await _httpClient.PostAsJsonAsync(
            url,
            user,
            s_jsonOptions);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<User>(
            s_jsonOptions);
    }

    /// <summary>
    /// Получает список пользователей (GET-запрос).
    /// </summary>
    /// <returns>Список пользователей.</returns>
    public async Task<List<User>> GetAllAsync()
    {
        using var response = await _httpClient.GetAsync(BaseUrl);
        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<UserListResponse>(s_jsonOptions);

        // Если сервер прислал пустоту, отдаем пустой список.
        return result?.Users ?? new List<User>();
    }
}
