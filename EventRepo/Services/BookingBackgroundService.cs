using EventRepo.Interfaces;
using EventRepo.Models;

namespace EventRepo.Services
{
    public class BookingBackgroundService : BackgroundService
    {
        private readonly IBookingService _bookingService;
        private readonly ILogger<BookingBackgroundService> _logger;

        public BookingBackgroundService(IBookingService bookingService, 
            ILogger<BookingBackgroundService> logger)
        {
            _bookingService = bookingService;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var pendingBookings = _bookingService.GetPendingBookings();

                    foreach (var booking in pendingBookings) 
                    {
                        await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

                        var processedBooking = new Booking(booking.Id, booking.EventId,
                            BookingStatus.Confirmed, booking.CreatedAt, DateTime.Now);

                        if (!_bookingService.UpdateBooking(processedBooking))
                            _logger.LogError("Ошибка при обновлении брони");
                    }

                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                } 
            }
        }
    }
}
