namespace BL_Reservation.Entities
{
    public class ResourceOperatingHours
    {
        public int Id { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly OpenTime { get; set; }
        public TimeOnly CloseTime { get; set; }
        public bool IsClosed { get; set; } = false;

        public int ResourceId { get; set; }
        public Resource Resource { get; set; } = default!;
    }
}
