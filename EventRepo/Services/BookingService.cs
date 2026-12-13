using EventRepo.Exceptions;
using EventRepo.Interfaces;
using EventRepo.Models;
using System.Collections.Concurrent;

namespace EventRepo.Services
{
    public class BookingService : IBookingService
    {
        private readonly ConcurrentDictionary<Guid, Booking> _bookings = new();
        private readonly IEventService _eventService;

        private readonly object _bookingLock = new();

        public BookingService(IEventService eventService)
        {
            _eventService = eventService;
        }

        public BookingService(IEventService eventService, IEnumerable<Booking> bookings)
        {
            _eventService = eventService;

            foreach (var booking in bookings)
            {
                _bookings[booking.Id] = booking;
            }
        }

        public Task<Booking?> CreateBookingAsync(Guid eventId)
        {
            lock (_bookingLock)
            {
                var ev = _eventService.GetEventById(eventId);
                if (ev is null)
                    return Task.FromResult<Booking?>(null);

                if (!ev.TryReserveSeats())
                    throw new NoAvailableSeatsException();

                var newBooking = new Booking(eventId);

                if (_bookings.TryAdd(newBooking.Id, newBooking))
                    return Task.FromResult<Booking?>(newBooking);

                ev.ReleaseSeats();
                throw new InvalidOperationException("Не удалось сгенерировать уникальный идентификатор брони.");
            }
        }

        public Task<Booking?> GetBookingByIdAsync(Guid bookingId)
        {
            return _bookings.TryGetValue(bookingId, out var booking)
                ? Task.FromResult<Booking?>(booking)
                : Task.FromResult<Booking?>(null);
        }

        public IEnumerable<Booking> GetPendingBookings() 
        {
            return _bookings.Values.Where(book => book.Status == BookingStatus.Pending);
        }

        public void ReleaseReservedSeat(Event ev)
        {
            lock (_bookingLock)
            {
                ev.ReleaseSeats();
            }
        }
    }
}
