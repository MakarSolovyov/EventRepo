namespace EventRepo.Models
{
    /// <summary>
    /// Класс, содержащий информацию по брони
    /// </summary>
    public class Booking
    {
        /// <summary>
        /// Идентификатор брони
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Идентификатор события, к которому относится бронь
        /// </summary>
        public Guid EventId { get; set; }

        /// <summary>
        /// Текущий статус брони
        /// </summary>
        public BookingStatus Status { get; set; }

        /// <summary>
        /// Время создания брони
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Время обработки брони
        /// </summary>
        public DateTime? ProcessedAt { get; set; }

        /// <summary>
        /// Конструктор для создания экземпляра класса Booking
        /// </summary>
        /// <param name="eventId">Идентификатор события, к которому относится бронь</param>
        public Booking(Guid eventId)
        {
            Id = Guid.NewGuid();
            EventId = eventId;
            Status = BookingStatus.Pending;
            CreatedAt = DateTime.Today;
            ProcessedAt = null;
        }
    }
}
