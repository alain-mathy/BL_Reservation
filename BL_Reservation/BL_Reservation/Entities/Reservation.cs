using BL_Reservation.Shared.Enums;

namespace BL_Reservation.Entities
{
    public class Reservation
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public ReservationStatus Status { get; set; } = ReservationStatus.Confirmed;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int UserId { get; set; }
        public User User { get; set; } = default!;

        public int ResourceId { get; set; }
        public Resource Resource { get; set; } = default!;

        // Nullable: only populated if this reservation belongs to a recurring series
        public int? RecurrenceRuleId { get; set; }
        public RecurrenceRule? RecurrenceRule { get; set; }
    }
}
