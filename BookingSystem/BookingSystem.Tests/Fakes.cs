namespace BookingSystem.Tests;
public class FakeEventRepository : IEventRepository
{
    public bool EventExists { get; set; } = true;

    public int AvailableSeats { get; set; } = 100;

    public int ReserveCallsCount { get; private set; }

    public int ReleaseCallsCount { get; private set; }

    // Сюда пишем вызовы по порядку, чтобы проверить,
    // что места освободили именно после резерва
    public List<string> Calls { get; } = new();

    public bool Exists(int eventId)
    {
        return EventExists;
    }

    public int GetAvailableSeats(int eventId)
    {
        return AvailableSeats;
    }

    public void ReserveSeats(int eventId, int seatsCount)
    {
        ReserveCallsCount++;
        Calls.Add("Reserve");
    }

    public void ReleaseSeats(int eventId, int seatsCount)
    {
        ReleaseCallsCount++;
        Calls.Add("Release");
    }
}

public class FakeBookingRepository : IBookingRepository
{
    // Вместо базы обычный список
    public List<Booking> SavedBookings { get; } = new();

    public void Save(Booking booking)
    {
        SavedBookings.Add(booking);
    }
}

public class FakePaymentService : IPaymentService
{
    // вернет оплата: получилось или нет
    public bool Result { get; set; } = true;

    public Exception? ExceptionToThrow { get; set; }

    public int CallsCount { get; private set; }

    public decimal LastAmount { get; private set; }

    public bool Charge(string customerEmail, decimal amount)
    {
        CallsCount++;
        LastAmount = amount;

        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }

        return Result;
    }
}

public class FakeClock : IClock
{
    // Время всегда одно и то же, поэтому его легко проверить
    public DateTimeOffset UtcNow { get; } =
        new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);
}

public class FakeBookingIdGenerator : IBookingIdGenerator
{
    //  не случайный id, а заранее известный
    public Guid Id { get; } =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    public Guid Create()
    {
        return Id;
    }
}
