using System; 
namespace BookingSystem;

public interface IEventRepository
{
    bool Exists(int eventId);
    int GetAvailableSeats(int eventId);
    void ReserveSeats(int eventId, int seatsCount);
    void ReleaseSeats(int eventId, int seatsCount);
}

/// <summary>
/// Сохранение бронирований
/// </summary>
public interface IBookingRepository
{
    void Save(Booking booking);
}

/// <summary>
/// Оплата
/// </summary>
public interface IPaymentService
{
    bool Charge(string customerEmail, decimal amount);
}

/// <summary>
/// Часы 
/// </summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}

/// <summary>
/// Выдает id для нового бронирования
/// </summary>
public interface IBookingIdGenerator
{
    Guid Create();
}