using EventRepo.Models;

namespace EventRepo.Interfaces
{
    public interface IBookingService
    {
        Booking? CreateBookingAsync(Guid eventId);
        Booking? GetBookingByIdAsync(Guid bookingId);
    }
}
