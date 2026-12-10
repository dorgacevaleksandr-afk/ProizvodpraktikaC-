using System.Globalization;
using System.Text;
using System.Xml.Linq;
using HttpPractice.Models;

namespace HttpPractice.Services;

/// <summary>
/// Достает курсы валют с сайта Центробанка.
/// </summary>
public class CurrencyService
{
    private const string BaseUrl =
        "https://www.cbr.ru/scripts/XML_daily.asp";

    private readonly HttpClient _httpClient;

    public CurrencyService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Получает курсы валют на выбранную дату.
    /// </summary>
    /// <param name="date">Дата, на которую нужны курсы.</param>
    /// <returns>Список курсов всех валют.</returns>
    public async Task<List<CurrencyRate>> GetRatesAsync(
        DateOnly date)
    {
        // ЦБ хочет дату в формате день/месяц/год.
        var dateText = date.ToString(
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture);
        var url = $"{BaseUrl}?date_req={dateText}";

        // Это обычный GET-запрос, как в Postman.
        using var response = await _httpClient.GetAsync(url);

        // Если сервер ответил не 2xx, тут вылетит исключение.
        response.EnsureSuccessStatusCode();

        // ЦБ отдает XML в windows-1251, поэтому читаем байты
        // и сами переводим их в текст нужной кодировкой.
        var bytes = await response.Content
            .ReadAsByteArrayAsync();
        var xmlText = Encoding.GetEncoding("windows-1251")
            .GetString(bytes);
        var document = XDocument.Parse(xmlText);

        // Каждая валюта лежит в теге Valute, достаем нужное.
        var rates =
            from valute in document.Descendants("Valute")
            select new CurrencyRate(
                valute.Element("CharCode")!.Value,
                int.Parse(valute.Element("Nominal")!.Value),
                valute.Element("Name")!.Value,
                ParseDecimal(valute.Element("Value")!.Value));

        return rates.ToList();
    }

    // В XML курс записан с запятой (62,1234), а decimal.Parse
    // с точкой дружит лучше. Меняем запятую и парсим.
    private static decimal ParseDecimal(string text)
    {
        var fixedText = text.Replace(',', '.');

        return decimal.Parse(
            fixedText,
            CultureInfo.InvariantCulture);
    }
}
