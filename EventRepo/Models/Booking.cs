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
        /// <param name="id">Идентификатор брони</param>
        /// <param name="eventId">Идентификатор события, к которому относится бронь</param>
        /// <param name="status">Текущий статус брони</param>
        /// <param name="createdAt">Время создания брони</param>
        /// <param name="processedAt">Время обработки брони</param>
        public Booking(Guid id, Guid eventId, BookingStatus status, DateTime createdAt, DateTime? processedAt)
        {
            Id = id;
            EventId = eventId;
            Status = status;
            CreatedAt = createdAt;
            ProcessedAt = processedAt;
        }

        /// <summary>
        /// Конструктор для создания экземпляра класса Booking по идентификатору события
        /// </summary>
        /// <param name="eventId">Идентификатор события, к которому относится бронь</param>
        public Booking(Guid eventId)
        {
            Id = Guid.NewGuid();
            EventId = eventId;
            Status = BookingStatus.Pending;
            CreatedAt = DateTime.Now;
            ProcessedAt = null;
        }

        public void Confirm(DateTime processedAt)
        {
            ChangeStatus(BookingStatus.Confirmed, processedAt);
        }

        public void Reject(DateTime processedAt)
        {
            ChangeStatus(BookingStatus.Rejected, processedAt);
        }

        private void ChangeStatus(BookingStatus status, DateTime processedAt)
        {
            ProcessedAt = processedAt;
            Status = status;
        }
    }
}
