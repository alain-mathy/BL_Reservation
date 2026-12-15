using BL_Reservation.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Reservation.Shared.DTOs.Resources
{
    public class ResourceDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ResourceType Type { get; set; }
        public string? ImageUrl { get; set; }
        public int? Capacity { get; set; }
        public string? Location { get; set; }
        public string? Identifier { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<ResourceOperatingHoursDto> OperatingHours { get; set; } = [];
    }
}
