using EventRepo.Models;

namespace EventRepo.Interfaces
{
    public interface IBookingService
    {
        Task<Booking?> CreateBookingAsync(Guid eventId);
        Task<Booking?> GetBookingByIdAsync(Guid bookingId);
        IEnumerable<Booking> GetPendingBookings();
        void ReleaseReservedSeat(Event ev);
    }
}
