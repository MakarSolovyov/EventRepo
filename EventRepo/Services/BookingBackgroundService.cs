using EventRepo.Interfaces;
using EventRepo.Models;

namespace EventRepo.Services
{
    public class BookingBackgroundService : BackgroundService
    {
        private readonly IBookingService _bookingService;
        private readonly IEventService _eventService;
        private readonly ILogger<BookingBackgroundService> _logger;
        private readonly SemaphoreSlim _processingSemaphore = new(1, 1);

        public BookingBackgroundService(IBookingService bookingService, IEventService eventService,
            ILogger<BookingBackgroundService> logger)
        {
            _bookingService = bookingService;
            _eventService = eventService;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var pendingBookings = _bookingService.GetPendingBookings();

                    var tasks = pendingBookings.Select(booking => ProcessBookingAsync(booking, stoppingToken));
                    await Task.WhenAll(tasks);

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

        private async Task ProcessBookingAsync(Booking booking, CancellationToken stoppingToken) 
        {
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

            await _processingSemaphore.WaitAsync(stoppingToken);

            Event? ev = null;

            try
            {
                stoppingToken.ThrowIfCancellationRequested();

                ev = _eventService.GetEventById(booking.EventId);
                if (ev is null)
                {
                    _logger.LogWarning($"Отсутствует событие {booking.EventId} для бронирования {booking.Id}");
                    
                    booking.Reject(DateTime.Now);

                    return;
                }

                booking.Confirm(DateTime.Now);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception) 
            {
                _logger.LogError(exception, $"Ошибка при обработке бронирования: {exception.Message}");

                if (booking.Status == BookingStatus.Pending) 
                {
                    booking.Reject(DateTime.Now);

                    if (ev is not null)
                        _bookingService.ReleaseReservedSeat(ev);
                }
            }
            finally
            {
                _processingSemaphore.Release();
            }
        }
    }
}
