using BL_Reservation.Shared.Enums;

namespace BL_Reservation.Entities
{
    public class Resource
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ResourceType Type { get; set; }
        public string? ImageUrl { get; set; }
        public int? Capacity { get; set; }
        public string? Location { get; set; }
        public string? Identifier { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ResourceOperatingHours> OperatingHours { get; set; } = [];
        public ICollection<Reservation> Reservations { get; set; } = [];
    }
}
