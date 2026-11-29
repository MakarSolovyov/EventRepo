using EventRepo.Interfaces;
using EventRepo.Models;
using EventRepo.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EventRepo.Controllers
{
    [Route("bookings")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        /// <summary>
        /// Метод возвращает данные по брони по указанному идентификатору
        /// </summary>
        /// <param name="id">Идентификатор для получения брони</param>
        /// <response code="200">Возвращается JSON-структура ApiResult&lt;Booking&gt; с деталями брони</response>
        /// <response code="404">Возвращается JSON-структура ApiResult с деталями ошибки</response>
        [ProducesResponseType(typeof(ApiResult<Booking>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
        [Produces("application/json")]
        [HttpGet("{id:Guid}")]
        public ActionResult<ApiBaseResult> GetBookingById([FromRoute] Guid id)
        {
            var booking = _bookingService.GetBookingByIdAsync(id);

            if (booking is null)
                return NotFound(new ApiResult
                {
                    Success = false,
                    StatusCode = HttpStatusCode.NotFound,
                    Message = $"Бронь с указанным ID = {id} не существует"
                });

            return Ok(new ApiResult<Booking>
            {
                Data = booking,
                Success = true,
                StatusCode = HttpStatusCode.OK,
                Message = "Получена бронь с указанным ID"
            });
        }
    }
}
