using EventRepo.Exceptions;
using EventRepo.Interfaces;
using EventRepo.Models;
using EventRepo.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace EventRepoTests
{
    public class BookingTests
    {
        private readonly BookingService _bookingService;
        private readonly EventService _eventService;

        public BookingTests()
        {
            List<Booking> bookings =
            [
                new Booking(
                    Guid.Parse("7f3a9c2e-4b1d-4e8f-9a6c-2d5e8b1f3a7c"),
                    Guid.Parse("7f3a9c2e-4b1d-4e8f-9a6c-2d5e8b1f3a7c"),
                    BookingStatus.Confirmed,
                    new DateTime(2026, 1, 1, 10, 0, 0),
                    new DateTime(2026, 1, 1, 11, 0, 0)),
                new Booking(
                    Guid.Parse("c4e2a8b6-1f3d-4a9e-8b7c-5d2e6f1a3c9b"),
                    Guid.Parse("c4e2a8b6-1f3d-4a9e-8b7c-5d2e6f1a3c9b"),
                    BookingStatus.Pending,
                    new DateTime(2026, 1, 1, 12, 0, 0),
                    null),
                new Booking(
                    Guid.Parse("2a8f5c1e-9d4b-4f7a-b3e6-8c1d5a2f7e4b"),
                    Guid.Parse("2a8f5c1e-9d4b-4f7a-b3e6-8c1d5a2f7e4b"),
                    BookingStatus.Confirmed,
                    new DateTime(2026, 1, 1, 13, 0, 0),
                    new DateTime(2026, 1, 1, 14, 0, 0))
            ];

            List<Event> events =
            [
                new Event(
                    Guid.Parse("7f3a9c2e-4b1d-4e8f-9a6c-2d5e8b1f3a7c"),
                    "Новое событие 1",
                    "Описание события 1",
                    new DateTime(2026, 1, 1, 10, 0, 0),
                    new DateTime(2026, 1, 1, 11, 0, 0), 10),
                new Event(
                    Guid.Parse("c4e2a8b6-1f3d-4a9e-8b7c-5d2e6f1a3c9b"),
                    "Новое событие 2",
                    "Описание события 2",
                    new DateTime(2026, 1, 1, 11, 0, 0),
                    new DateTime(2026, 1, 1, 12, 0, 0), 10),
                new Event(
                    Guid.Parse("2a8f5c1e-9d4b-4f7a-b3e6-8c1d5a2f7e4b"),
                    "Новое событие 3",
                    "Описание события 3",
                    new DateTime(2026, 1, 1, 12, 0, 0),
                    new DateTime(2026, 1, 1, 13, 0, 0), 5)
            ];

            _eventService = new EventService(events);
            _bookingService = new BookingService(_eventService, bookings);
        }

        [Fact]
        public async Task CreateBooking_NewEvent_ShouldReturnNewBookingInfo()
        {
            // Arrange
            var expectedEventId = Guid.Parse("7f3a9c2e-4b1d-4e8f-9a6c-2d5e8b1f3a7c");
            var expectedBookingStatus = BookingStatus.Pending;

            // Могу выполнить тут данное действие, т.к. покрыл его отдельным тестом
            var existedEvent = _eventService.GetEventById(expectedEventId);
            Assert.NotNull(existedEvent);

            // Act

            var result = await _bookingService.CreateBookingAsync(existedEvent!.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedEventId, result!.EventId);
            Assert.Equal(expectedBookingStatus, result!.Status);
        }

        [Fact]
        public async Task CreateBookingsByOneEvent_ExistingEvent_ShouldReturnsUniqueIds()
        {
            // Arrange
            var expectedEventId = Guid.Parse("7f3a9c2e-4b1d-4e8f-9a6c-2d5e8b1f3a7c");

            // Act
            var result1 = await _bookingService.CreateBookingAsync(expectedEventId);
            var result2 = await _bookingService.CreateBookingAsync(expectedEventId);

            // Assert
            Assert.NotNull(result1);
            Assert.NotNull(result2);
            Assert.Equal(expectedEventId, result1!.EventId);
            Assert.Equal(expectedEventId, result2!.EventId);
            Assert.NotEqual(result1!.Id, result2!.Id);
        }

        [Fact]
        public async Task GetBookingById_ExistingId_ShouldReturnBookingInfo()
        {
            // Arrange
            var expectedBooking = new Booking(
                    Guid.Parse("7f3a9c2e-4b1d-4e8f-9a6c-2d5e8b1f3a7c"),
                    Guid.Parse("7f3a9c2e-4b1d-4e8f-9a6c-2d5e8b1f3a7c"),
                    BookingStatus.Confirmed,
                    new DateTime(2026, 1, 1, 10, 0, 0),
                    new DateTime(2026, 1, 1, 11, 0, 0));

            // Act
            var result = await _bookingService.GetBookingByIdAsync(expectedBooking.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equivalent(result, expectedBooking);
        }

        [Fact]
        public async Task GetBookingById_AfterUpdate_ShouldReturnUpdatedStatus()
        {
            // Arrange

            using var backgroundService = new BookingBackgroundService(_bookingService, _eventService,
                NullLogger<BookingBackgroundService>.Instance);

            var pendingBookingId = Guid.Parse("c4e2a8b6-1f3d-4a9e-8b7c-5d2e6f1a3c9b");
            var expectedBookingStatus = BookingStatus.Confirmed;

            // Act

            await backgroundService.StartAsync(CancellationToken.None);
            await Task.Delay(TimeSpan.FromSeconds(12));

            await backgroundService.StopAsync(CancellationToken.None);
            var bookingAfter = await _bookingService.GetBookingByIdAsync(pendingBookingId);

            // Assert
            Assert.Equal(expectedBookingStatus, bookingAfter!.Status);
            Assert.NotNull(bookingAfter.ProcessedAt);
        }

        [Fact]
        public async Task CreateBooking_MissingEvent_ShouldReturnNull()
        {
            // Arrange
            var missingEventId = Guid.NewGuid();

            // Act
            var result = await _bookingService.CreateBookingAsync(missingEventId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateBooking_DeletedEvent_ShouldReturnNull()
        {
            // Arrange
            var deletedEventId = Guid.Parse("7f3a9c2e-4b1d-4e8f-9a6c-2d5e8b1f3a7c");

            // Могу выполнить тут данное действие, т.к. покрыл его отдельным тестом
            var isDeleted = _eventService.DeleteEvent(deletedEventId);
            Assert.True(isDeleted);

            // Act

            var result = await _bookingService.CreateBookingAsync(deletedEventId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetBookingById_MissingId_ShouldReturnNull()
        {
            // Arrange
            var missingBookingId = Guid.NewGuid();

            // Act
            var booking = await _bookingService.GetBookingByIdAsync(missingBookingId);

            // Assert
            Assert.Null(booking);
        }

        [Fact]
        public void Confirm_WhenPending_SetsConfirmedStatusAndProcessedAt()
        {
            // Arrange
            var booking = new Booking(Guid.NewGuid());
            var processedAt = booking.CreatedAt.AddMinutes(1);

            // Act
            booking.Confirm(processedAt);

            // Assert
            Assert.Equal(BookingStatus.Confirmed, booking.Status);
            Assert.Equal(processedAt, booking.ProcessedAt);
        }

        [Fact]
        public void Reject_WhenPending_SetsRejectedStatusAndProcessedAt()
        {
            // Arrange
            var booking = new Booking(Guid.NewGuid());
            var processedAt = booking.CreatedAt.AddMinutes(1);

            // Act
            booking.Reject(processedAt);

            // Assert
            Assert.Equal(BookingStatus.Rejected, booking.Status);
            Assert.Equal(processedAt, booking.ProcessedAt);
        }

        [Fact]
        public async Task CreateBooking_WhenSeatIsAvailable_DecreasesAvailableSeats()
        {
            // Arrange
            var ev = _eventService.GetEventById(Guid.Parse("7f3a9c2e-4b1d-4e8f-9a6c-2d5e8b1f3a7c"));
            var prevSeatsNumber = ev.AvailableSeats;

            // Act
            var newBooking = await _bookingService.CreateBookingAsync(ev.Id);

            // Assert
            Assert.NotNull(newBooking);
            Assert.Equal(ev.Id, newBooking.EventId);
            Assert.Equal(prevSeatsNumber - 1, ev.AvailableSeats);
        }

        [Fact]
        public async Task CreateBookings_UpToCapacity_ShouldReturnUniqueIdsAndRejectsNextRequest()
        {
            // Arrange
            var ev = _eventService.GetEventById(Guid.Parse("7f3a9c2e-4b1d-4e8f-9a6c-2d5e8b1f3a7c"));
            var bookings = new List<Booking>();
            var bookingNumber = ev.TotalSeats;
            var availableSeatNumber = 0;

            // Act
            for (var i = 0; i < bookingNumber; i++)
            {
                var booking = await _bookingService.CreateBookingAsync(ev.Id);

                Assert.NotNull(booking);
                bookings.Add(booking);
            }

            // Assert
            Assert.Equal(bookingNumber, bookings.Select(booking => booking.Id).Distinct().Count());
            Assert.Equal(availableSeatNumber, ev.AvailableSeats);
        }

        [Fact]
        public async Task CreateBooking_WhenNoSeatsAreAvailable_ShouldThrowNoAvailableSeatsException()
        {
            // Arrange
            var ev = _eventService.GetEventById(Guid.Parse("7f3a9c2e-4b1d-4e8f-9a6c-2d5e8b1f3a7c"));
            Assert.True(ev.TryReserveSeats(ev.TotalSeats));

            // Act and Assert
            await Assert.ThrowsAsync<NoAvailableSeatsException>(() => _bookingService.CreateBookingAsync(ev.Id));

            Assert.Equal(0, ev.AvailableSeats);
        }

        // Тест на бронирование для несуществующего события уже есть - CreateBooking_MissingEvent_ShouldReturnNull

        // Тест на бронирование при отсутствии мест уже есть - CreateBooking_WhenNoSeatsAreAvailable_ShouldThrowNoAvailableSeatsException

        [Theory]
        [InlineData(true, BookingStatus.Confirmed)]
        [InlineData(false, BookingStatus.Rejected)]
        public void ProcessBooking_WhenPending_SetsStatusAndProcessedAt(bool confirm, BookingStatus expectedStatus)
        {
            // Arrange
            var booking = new Booking(Guid.NewGuid());
            var processedAt = booking.CreatedAt.AddMinutes(1);

            // Act
            if (confirm)
                booking.Confirm(processedAt);
            else
                booking.Reject(processedAt);

            // Assert
            Assert.Equal(expectedStatus, booking.Status);
            Assert.Equal(processedAt, booking.ProcessedAt);
        }

        [Fact]
        public async Task RejectAndReleaseSeat_RestoresAvailabilityAndAllowsAnotherBooking()
        {
            // Arrange
            var ev = _eventService.GetEventById(Guid.Parse("7f3a9c2e-4b1d-4e8f-9a6c-2d5e8b1f3a7c"));
            var availableSeatNumber = ev.AvailableSeats;

            // Act
            var firstBooking = await _bookingService.CreateBookingAsync(ev.Id);
            firstBooking.Reject(firstBooking.CreatedAt.AddMinutes(1));
            _bookingService.ReleaseReservedSeat(ev);

            // Assert
            Assert.Equal(BookingStatus.Rejected, firstBooking.Status);
            Assert.Equal(availableSeatNumber, ev.AvailableSeats);
            
            // Act
            var secondBooking = await _bookingService.CreateBookingAsync(ev.Id);

            // Assert
            Assert.Equal(ev.Id, secondBooking.EventId);
            Assert.NotEqual(firstBooking.Id, secondBooking.Id);
            Assert.Equal(availableSeatNumber - 1, ev.AvailableSeats);
        }

        [Fact]
        public async Task CreateBookings_ConcurrentRequests_PreventsOverbooking()
        {
            // Arrange
            var ev = _eventService.GetEventById(Guid.Parse("2a8f5c1e-9d4b-4f7a-b3e6-8c1d5a2f7e4b"));
            var requestNumber = 20;

            // Act
            var requests = Enumerable.Range(0, requestNumber)
                .Select(_ => Task.Run(async () =>
                {
                    try
                    {
                        var booking = await _bookingService.CreateBookingAsync(ev.Id);
                        Assert.NotNull(booking);
                        return true;
                    }
                    catch (NoAvailableSeatsException)
                    {
                        return false;
                    }
                })).ToArray();

            var results = await Task.WhenAll(requests);

            // Assert
            Assert.Equal(5, results.Count(succeeded => succeeded));
            Assert.Equal(15, results.Count(succeeded => !succeeded));
            Assert.Equal(0, ev.AvailableSeats);
        }

        [Fact]
        public async Task CreateBookings_ConcurrentRequests_ShouldReturnUniqueIds()
        {
            // Arrange
            var ev = _eventService.GetEventById(Guid.Parse("7f3a9c2e-4b1d-4e8f-9a6c-2d5e8b1f3a7c"));
            var requestNumber = 10;

            // Act
            var requests = Enumerable.Range(0, 10)
                .Select(_ => Task.Run(async () =>
                {
                    return await _bookingService.CreateBookingAsync(ev.Id);
                })).ToArray();

            var bookings = await Task.WhenAll(requests);

            // Assert
            Assert.All(bookings, booking => Assert.NotNull(booking));
            Assert.Equal(requestNumber, bookings.Select(booking => booking!.Id).Distinct().Count());
            Assert.Equal(0, ev.AvailableSeats);
        }
    }
}
