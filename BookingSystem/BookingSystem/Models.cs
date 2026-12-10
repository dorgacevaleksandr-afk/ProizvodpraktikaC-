using System; 
namespace BookingSystem;

/// <summary>
/// Статус бронирования
/// </summary>
public enum BookingStatus
{
    Confirmed,
    PaymentFailed
}

/// <summary>
/// присылает клиент когда хочет забронировать места
/// </summary>
public sealed record BookingRequest(
    int EventId,
    string CustomerEmail,
    int SeatsCount,
    decimal PricePerSeat);

/// <summary>
/// Готовое бронирование
/// </summary>
public sealed record Booking(
    Guid Id,
    int EventId,
    string CustomerEmail,
    int SeatsCount,
    decimal TotalAmount,
    DateTimeOffset CreatedAt,
    BookingStatus Status);