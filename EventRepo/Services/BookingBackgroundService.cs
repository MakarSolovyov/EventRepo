using EventRepo.Interfaces;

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

                        booking.Confirm(DateTime.Now);
                    }

                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception exception) 
                {
                    _logger.LogError(exception, $"Ошибка при работе фонового сервиса: {exception.Message}");
                }
            }
        }
    }
}
