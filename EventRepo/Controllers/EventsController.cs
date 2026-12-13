using EventRepo.Exceptions;
using EventRepo.Interfaces;
using EventRepo.Models;
using EventRepo.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EventRepo.Controllers
{
    [Route("events")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;
        private readonly IBookingService _bookingService;

        public EventsController(IEventService eventService, IBookingService bookingService) 
        {
            _eventService = eventService;
            _bookingService = bookingService;
        }

        /// <summary>
        /// Метод возвращает данные всех по всем событиям
        /// </summary>
        /// <response code="200">Возвращается JSON-структура ApiResult&lt;PaginatedResult&lt;Event&gt;&gt;
        /// с деталями всех имеющихся в коллекции событий</response>
        [ProducesResponseType(typeof(ApiResult<PaginatedResult<Event>>), StatusCodes.Status200OK)]
        [Produces("application/json")]
        [HttpGet]
        public ActionResult<ApiResult<PaginatedResult<Event>>> GetAllEvents([FromQuery] EventFilterDTO filter) 
        {
            var events = _eventService.GetAllEvents(filter.Title, filter.From, filter.To, filter.Page, filter.PageSize);

            return Ok(new ApiResult<PaginatedResult<Event>>
            {
                Data = events,
                Success = true,
                StatusCode = HttpStatusCode.OK,
                Message = $"Получена страница {events.Page} из {events.TotalCount} событий " +
                  $"(элементов на странице: {events.ItemCount})"
            });
        }

        /// <summary>
        /// Метод возвращает данные по событию по указанному идентификатору
        /// </summary>
        /// <param name="id">Идентификатор для получения события</param>
        /// <response code="200">Возвращается JSON-структура ApiResult&lt;Event&gt; с деталями события</response>
        /// <response code="404">Возвращается JSON-структура ApiResult с деталями ошибки</response>
        [ProducesResponseType(typeof(ApiResult<Event>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
        [Produces("application/json")]
        [HttpGet("{id:Guid}")]
        public ActionResult<ApiBaseResult> GetEventById(Guid id)
        {
            var ev = _eventService.GetEventById(id);

            if (ev is null)
                return NotFound(new ApiResult
                {
                    Success = false,
                    StatusCode = HttpStatusCode.NotFound,
                    Message = $"Событие с указанным ID = {id} не существует"
                });

            return Ok(new ApiResult<Event>
            {
                Data = ev,
                Success = true,
                StatusCode = HttpStatusCode.OK,
                Message = $"Получено событие с указанным ID = {id}"
            });
        }

        /// <summary>
        /// Метод записывает данные по новому событию в коллекцию
        /// </summary>
        /// <param name="eventDTO">Данные по новому событию</param>
        /// <response code="201">Возвращается JSON-структура ApiResult с деталями операции</response>
        /// <response code="400">Возвращается JSON-структура ApiResult с деталями ошибки</response>
        /// <response code="409">Возвращается JSON-структура ApiResult с деталями ошибки</response>
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status409Conflict)]
        [Produces("application/json")]
        [HttpPost]
        public ActionResult<ApiResult> CreateEvent([FromBody] EventDTO eventDTO)
        {
            var newEvent = _eventService.CreateEvent(eventDTO);

            if (newEvent is null)
                return Conflict(new ApiResult
                {
                    Success = false,
                    StatusCode = HttpStatusCode.Conflict,
                    Message = $"Событие с указанным ID уже существует"
                });

            return CreatedAtAction(nameof(GetEventById), new { id = newEvent.Id }, new ApiResult
            {
                Success = true,
                StatusCode = HttpStatusCode.Created,
                Message = $"Добавлено новое событие"
            });
        }

        /// <summary>
        /// Метод обновляет данные по событию в коллекции
        /// </summary>
        /// <param name="id">Идентификатор события</param>
        /// <param name="eventDTO">Данные по обновленному событию</param>
        /// <response code="204">HTTP статус код без контента</response>
        /// <response code="400">Возвращается JSON-структура ApiResult с деталями ошибки</response>
        /// <response code="404">Возвращается JSON-структура ApiResult с деталями ошибки</response>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
        [Produces("application/json")]
        [HttpPut("{id:Guid}")]
        public ActionResult<ApiBaseResult> UpdateEvent([FromRoute] Guid id, [FromBody] EventDTO eventDTO)
        {
            if (!_eventService.UpdateEvent(id, eventDTO))
                return NotFound(new ApiResult
                {
                    Success = false,
                    StatusCode = HttpStatusCode.NotFound,
                    Message = $"Событие с указанным ID = {id} не существует"
                });

            return NoContent();
        }

        /// <summary>
        /// Метод удаляет указанное по идентификатору событие из коллекции
        /// </summary>
        /// <param name="id">Идентификатор события</param>
        /// <response code="204">HTTP статус код без контента</response>
        /// <response code="404">Возвращается JSON-структура ApiResult с деталями ошибки</response>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
        [Produces("application/json")]
        [HttpDelete("{id:Guid}")]
        public ActionResult<ApiBaseResult> DeleteEvent(Guid id)
        {
            if (!_eventService.DeleteEvent(id))
            {
                return NotFound(new ApiResult
                {
                    Success = false,
                    StatusCode = HttpStatusCode.NotFound,
                    Message = $"Событие с указанным ID = {id} не существует"
                });
            }

            return NoContent();
        }

        /// <summary>
        /// Метод создает бронирование указанного события в коллекции
        /// </summary>
        /// <param name="eventId">Идентификатор события, к которому относится бронь</param>
        /// <response code="202">Возвращается JSON-структура ApiResult&lt;Booking&gt; с деталями брони</response>
        /// <response code="500">Возвращается JSON-структура ApiResult с деталями ошибки</response>
        /// <response code="404">Возвращается JSON-структура ApiResult с деталями ошибки</response>
        [ProducesResponseType(typeof(ApiResult<Booking>), StatusCodes.Status202Accepted)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status409Conflict)]
        [Produces("application/json")]
        [HttpPost("{eventId:Guid}/book")]
        public async Task<ActionResult<ApiBaseResult>> CreateBooking([FromRoute] Guid eventId)
        {
            try
            {
                var newBooking = await _bookingService.CreateBookingAsync(eventId);

                if (newBooking is null)
                {
                    return NotFound(new ApiResult
                    {
                        Success = false,
                        StatusCode = HttpStatusCode.NotFound,
                        Message = $"Событие с указанным ID = {eventId} не существует"
                    });
                }

                return AcceptedAtAction(
                    nameof(BookingsController.GetBookingById),
                    "Bookings",
                    new { id = newBooking.Id },
                    new ApiResult<Booking>
                    {
                        Data = newBooking,
                        Success = true,
                        StatusCode = HttpStatusCode.Accepted,
                        Message = "Добавлена новая бронь"
                    });
            }
            catch (InvalidOperationException)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new ApiResult
                    {
                        Success = false,
                        StatusCode = HttpStatusCode.InternalServerError,
                        Message = "Не удалось создать бронь: сгенерированный идентфиикатор уже существует"
                    });
            }
            catch (NoAvailableSeatsException)
            {
                return StatusCode(
                    StatusCodes.Status409Conflict,
                    new ApiResult
                    {
                        Success = false,
                        StatusCode = HttpStatusCode.Conflict,
                        Message = "Не удалось создать бронь: нет свободных мест в событии"
                    });
            }
        }
    }
}
