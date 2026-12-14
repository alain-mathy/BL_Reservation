using BL_Reservation.Shared.Enums;

namespace BL_Reservation.Entities
{
    public class RecurrenceRule
    {
        public int Id { get; set; }
        public RecurrenceFrequency Frequency { get; set; }
        public int Interval { get; set; } = 1; // e.g., every 1 week, every 2 days
        public DateOnly EndDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Reservation> Reservations { get; set; } = [];
    }
}
