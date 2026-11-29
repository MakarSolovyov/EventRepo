using EventRepo.Models;
using EventRepo.Models.DTO;

namespace EventRepo.Interfaces
{
    public interface IBookingService
    {
        Booking? CreateBookingAsync(Guid eventId);
        Booking? GetBookingByIdAsync(Guid bookingId);
        IEnumerable<Booking> GetPendingBookings();
        bool UpdateBooking(Booking booking);
    }
}
