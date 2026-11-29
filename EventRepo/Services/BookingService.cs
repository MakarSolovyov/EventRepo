using EventRepo.Interfaces;
using EventRepo.Models;
using EventRepo.Models.DTO;
using System.Collections.Concurrent;

namespace EventRepo.Services
{
    public class BookingService : IBookingService
    {
        private readonly ConcurrentDictionary<Guid, Booking> _bookings = new();

        public BookingService() { }

        public Booking? CreateBookingAsync(Guid eventId)
        {
            var newBooking = new Booking(eventId);

            if (_bookings.TryAdd(newBooking.Id, newBooking))
                return newBooking;

            return null;
        }

        public Booking? GetBookingByIdAsync(Guid bookingId)
        {
            return _bookings.TryGetValue(bookingId, out var booking)
                ? booking
                : null;
        }

        public IEnumerable<Booking> GetPendingBookings() 
        {
            return _bookings.Values.Where(book => book.Status == BookingStatus.Pending);
        }

        public bool UpdateBooking(Booking booking)
        {
            while (_bookings.TryGetValue(booking.Id, out var current))
            {
                if (_bookings.TryUpdate(booking.Id, booking, current))
                    return true;
            }

            return false;
        }
    }
}
