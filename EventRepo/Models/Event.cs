namespace EventRepo.Models
{
    /// <summary>
    /// Класс, содержащий информацию по событию
    /// </summary>
    public class Event
    {
        /// <summary>
        /// Идентификатор события
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Наименование события
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Описание события
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Время начала события
        /// </summary>
        public DateTime StartAt { get; set; }

        /// <summary>
        /// Время завершения события
        /// </summary>
        public DateTime EndAt { get; set; }

        /// <summary>
        /// Общее количество мест на событии
        /// </summary>
        public int TotalSeats { get; set; }

        /// <summary>
        /// Текущее количество свободных мест
        /// </summary>
        public int AvailableSeats { get; set; }

        /// <summary>
        /// Конструктор для создания экземпляра класса Event
        /// </summary>
        /// <param name="id">Идентификатор события</param>
        /// <param name="title">Наименование события</param>
        /// <param name="description">Описание события</param>
        /// <param name="startAt">Время начала события</param>
        /// <param name="endAt">Время завершения события</param>
        /// <param name="totalSeats">Общее количество мест на событии</param>
        public Event(Guid id, string title, string description, DateTime startAt, DateTime endAt, int totalSeats) 
        {
            Id = id; 
            Title = title; 
            Description = description; 
            StartAt = startAt; 
            EndAt = endAt;
            TotalSeats = totalSeats;
            AvailableSeats = totalSeats;
        }

        public bool TryReserveSeats(int count = 1) 
        {
            if (count <= 0 || count > AvailableSeats) 
            {
                return false;
            }

            AvailableSeats -= count;
            return true;
        }

        public void ReleaseSeats(int count = 1)
        {
            if (count <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }

            if (count > TotalSeats - AvailableSeats)
            {
                throw new InvalidOperationException("Нельзя освободить больше мест, чем было зарезервировано.");
            }

            AvailableSeats += count;
        }
    }
}
