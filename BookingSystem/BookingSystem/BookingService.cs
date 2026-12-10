using System;
namespace BookingSystem;

/// <summary>
/// Сервис, который делает бронирования
/// </summary>
public sealed class BookingService
{
    private const int MinSeats = 1;
    private const int MaxSeats = 10;

    private readonly IEventRepository _eventRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IPaymentService _paymentService;
    private readonly IClock _clock;
    private readonly IBookingIdGenerator _idGenerator;

    /// <summary>
    /// Получаем все зависимости снаружи
    /// </summary>
    public BookingService(
        IEventRepository eventRepository,
        IBookingRepository bookingRepository,
        IPaymentService paymentService,
        IClock clock,
        IBookingIdGenerator idGenerator)
    {
        _eventRepository = eventRepository;
        _bookingRepository = bookingRepository;
        _paymentService = paymentService;
        _clock = clock;
        _idGenerator = idGenerator;
    }

    public Booking CreateBooking(BookingRequest request)
    {
        ValidateRequest(request);
        CheckAvailability(request);

        var totalAmount = request.SeatsCount * request.PricePerSeat;
        Guid id = _idGenerator.Create();
        DateTimeOffset createdAt = _clock.UtcNow;

        _eventRepository.ReserveSeats(request.EventId, request.SeatsCount);

        bool isPaid;

        try
        {
            isPaid = _paymentService.Charge(request.CustomerEmail, totalAmount);
        }
        catch (Exception)
        {
            ReleaseSeats(request);
            throw;
        }

        if (!isPaid)
        {
            ReleaseSeats(request);
        }

        var status = isPaid ? BookingStatus.Confirmed : BookingStatus.PaymentFailed;

        var booking = new Booking(
            id,
            request.EventId,
            request.CustomerEmail,
            request.SeatsCount,
            totalAmount,
            createdAt,
            status);

        _bookingRepository.Save(booking);

        return booking;
    }

    private static void ValidateRequest(BookingRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.EventId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request),
                "Id мероприятия должен быть больше нуля.");
        }

        if (string.IsNullOrWhiteSpace(request.CustomerEmail)
            || !request.CustomerEmail.Contains('@'))
        {
            throw new ArgumentException(
                "Почта пустая или в ней нет @.",
                nameof(request));
        }

        if ((request.SeatsCount < MinSeats) || (request.SeatsCount > MaxSeats))
        {
            throw new ArgumentOutOfRangeException(
                nameof(request),
                "Можно забронировать от 1 до 10 мест.");
        }

        if (request.PricePerSeat <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request),
                "Цена должна быть больше нуля.");
        }
    }

    private void CheckAvailability(BookingRequest request)
    {
        if (!_eventRepository.Exists(request.EventId))
        {
            throw new InvalidOperationException("Такого мероприятия нет.");
        }

        var availableSeats = _eventRepository.GetAvailableSeats(request.EventId);

        if (availableSeats < request.SeatsCount)
        {
            throw new InvalidOperationException("Свободных мест не хватает.");
        }
    }

    private void ReleaseSeats(BookingRequest request)
    {
        _eventRepository.ReleaseSeats(request.EventId, request.SeatsCount);
    }
}