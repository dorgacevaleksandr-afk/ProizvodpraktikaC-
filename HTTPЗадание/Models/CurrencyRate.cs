namespace HttpPractice.Models;

/// <summary>
/// Курс одной валюты от Центробанка.
/// </summary>
/// <param name="CharCode">Буквенный код, например USD.</param>
/// <param name="Nominal">За сколько единиц валюты курс.</param>
/// <param name="Name">Название валюты по-русски.</param>
/// <param name="Value">
/// Сколько рублей стоит Nominal единиц.
/// </param>
public record CurrencyRate(
    string CharCode,
    int Nominal,
    string Name,
    decimal Value);
