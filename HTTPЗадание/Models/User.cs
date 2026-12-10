namespace HttpPractice.Models;

/// <summary>
/// Пользователь, которого мы получаем от сервера.
/// </summary>
/// <param name="Id">Номер пользователя.</param>
/// <param name="FirstName">Имя.</param>
/// <param name="LastName">Фамилия.</param>
/// <param name="Age">Возраст.</param>
public record User(
    int Id,
    string FirstName,
    string LastName,
    int Age);

/// <summary>
/// Данные нового пользователя, которые мы отправляем.
/// </summary>
/// <param name="FirstName">Имя.</param>
/// <param name="LastName">Фамилия.</param>
/// <param name="Age">Возраст.</param>
public record NewUser(
    string FirstName,
    string LastName,
    int Age);

/// <summary>
/// Ответ сервера на запрос списка пользователей.
/// </summary>
/// <param name="Users">Сами пользователи.</param>
/// <param name="Total">
/// Сколько всего пользователей на сервере.
/// </param>
public record UserListResponse(
    List<User> Users,
    int Total);
