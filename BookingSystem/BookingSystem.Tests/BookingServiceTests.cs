using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace BookingSystem.Tests;

[TestClass]
public class BookingServiceTests
{
    private FakeEventRepository _eventRepository = null!;
    private FakeBookingRepository _bookingRepository = null!;
    private FakePaymentService _paymentService = null!;
    private FakeClock _clock = null!;
    private FakeBookingIdGenerator _idGenerator = null!;
    private BookingService _bookingService = null!;

    [TestInitialize]
    public void Setup()
    {
        _eventRepository = new FakeEventRepository();
        _bookingRepository = new FakeBookingRepository();
        _paymentService = new FakePaymentService();
        _clock = new FakeClock();
        _idGenerator = new FakeBookingIdGenerator();

        _bookingService = new BookingService(
            _eventRepository,
            _bookingRepository,
            _paymentService,
            _clock,
            _idGenerator);
    }

    [TestMethod]
    public void CreateBooking_ValidRequest_ReturnsConfirmedBooking()
    {
        var request = CreateRequest(seatsCount: 2, price: 500);

        var booking = _bookingService.CreateBooking(request);

        Assert.AreEqual(_idGenerator.Id, booking.Id);
        Assert.AreEqual(_clock.UtcNow, booking.CreatedAt);
        Assert.AreEqual(2, booking.SeatsCount);
        Assert.AreEqual(1000m, booking.TotalAmount);
        Assert.AreEqual(BookingStatus.Confirmed, booking.Status);
        Assert.AreEqual(1, _eventRepository.ReserveCallsCount);
        Assert.AreEqual(0, _eventRepository.ReleaseCallsCount);
        Assert.AreEqual(1, _paymentService.CallsCount);
        Assert.AreEqual(1000m, _paymentService.LastAmount);
        Assert.AreEqual(1, _bookingRepository.SavedBookings.Count);
        Assert.AreEqual(booking, _bookingRepository.SavedBookings[0]);
    }

    [TestMethod]
    public void CreateBooking_PaymentFails_SavesFailedBooking()
    {
        _paymentService.Result = false;
        var request = CreateRequest();

        var booking = _bookingService.CreateBooking(request);

        Assert.AreEqual(
            BookingStatus.PaymentFailed,
            booking.Status);
        Assert.AreEqual(1, _bookingRepository.SavedBookings.Count);
        Assert.AreEqual(booking, _bookingRepository.SavedBookings[0]);
    }

    [TestMethod]
    public void CreateBooking_PaymentFails_ReleasesReservedSeats()
    {
        _paymentService.Result = false;
        var request = CreateRequest();

        _bookingService.CreateBooking(request);

        Assert.AreEqual(1, _eventRepository.ReleaseCallsCount);

        CollectionAssert.AreEqual(
            new[] { "Reserve", "Release" },
            _eventRepository.Calls);
    }

    [TestMethod]
    public void CreateBooking_PaymentThrows_ReleasesSeatsAndRethrows()
    {
        var expectedException =
            new InvalidOperationException("Платежка сломалась.");
        _paymentService.ExceptionToThrow = expectedException;
        var request = CreateRequest();

        var actualException =
            Assert.ThrowsException<InvalidOperationException>(
                () => _bookingService.CreateBooking(request));

        Assert.AreSame(expectedException, actualException);
        Assert.AreEqual(1, _eventRepository.ReleaseCallsCount);
        Assert.AreEqual(0, _bookingRepository.SavedBookings.Count);
    }

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(11)]
    [DataRow(100)]
    public void CreateBooking_WrongSeatsCount_Throws(int seatsCount)
    {
        var request = CreateRequest(seatsCount: seatsCount);

        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => _bookingService.CreateBooking(request));

        AssertNothingHappened();
    }

    [TestMethod]
    public void CreateBooking_NullRequest_Throws()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => _bookingService.CreateBooking(null!));

        AssertNothingHappened();
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("student.mail.ru")]
    public void CreateBooking_WrongEmail_Throws(string email)
    {
        var request = CreateRequest() with { CustomerEmail = email };

        Assert.ThrowsException<ArgumentException>(
            () => _bookingService.CreateBooking(request));

        AssertNothingHappened();
    }

    [DataTestMethod]
    [DataRow(0, 100)]
    [DataRow(-5, 100)]
    [DataRow(1, 0)]
    [DataRow(1, -100)]
    public void CreateBooking_WrongEventIdOrPrice_Throws(
        int eventId,
        int price)
    {
        var request = CreateRequest(price: price)
            with { EventId = eventId };

        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => _bookingService.CreateBooking(request));

        AssertNothingHappened();
    }

    [TestMethod]
    public void CreateBooking_EventNotFound_Throws()
    {
        _eventRepository.EventExists = false;
        var request = CreateRequest();

        Assert.ThrowsException<InvalidOperationException>(
            () => _bookingService.CreateBooking(request));

        AssertNothingHappened();
    }

    [TestMethod]
    public void CreateBooking_NotEnoughSeats_Throws()
    {
        _eventRepository.AvailableSeats = 2;
        var request = CreateRequest(seatsCount: 3);

        Assert.ThrowsException<InvalidOperationException>(
            () => _bookingService.CreateBooking(request));

        AssertNothingHappened();
    }

    [DataTestMethod]
    [DataRow(1, 100, 100)]
    [DataRow(2, 500, 1000)]
    [DataRow(3, 1250, 3750)]
    public void CreateBooking_ValidRequest_CalculatesTotalAmount(
        int seatsCount,
        int price,
        int expectedAmount)
    {
        var request = CreateRequest(seatsCount, price);

        var booking = _bookingService.CreateBooking(request);

        Assert.AreEqual((decimal)expectedAmount, booking.TotalAmount);
    }

    private static BookingRequest CreateRequest(
        int seatsCount = 2,
        decimal price = 500)
    {
        return new BookingRequest(
            1,
            "student@mail.ru",
            seatsCount,
            price);
    }
    private void AssertNothingHappened()
    {
        Assert.AreEqual(0, _eventRepository.ReserveCallsCount);
        Assert.AreEqual(0, _eventRepository.ReleaseCallsCount);
        Assert.AreEqual(0, _paymentService.CallsCount);
        Assert.AreEqual(0, _bookingRepository.SavedBookings.Count);
    }
}
