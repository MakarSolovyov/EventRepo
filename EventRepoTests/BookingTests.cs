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
                    new DateTime(2026, 1, 1, 11, 0, 0)),
                new Event(
                    Guid.Parse("c4e2a8b6-1f3d-4a9e-8b7c-5d2e6f1a3c9b"),
                    "Новое событие 2",
                    "Описание события 2",
                    new DateTime(2026, 1, 1, 11, 0, 0),
                    new DateTime(2026, 1, 1, 12, 0, 0)),
                new Event(
                    Guid.Parse("2a8f5c1e-9d4b-4f7a-b3e6-8c1d5a2f7e4b"),
                    "Новое событие 3",
                    "Описание события 3",
                    new DateTime(2026, 1, 1, 12, 0, 0),
                    new DateTime(2026, 1, 1, 13, 0, 0))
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

            using var backgroundService = new BookingBackgroundService(_bookingService,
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
    }
}
