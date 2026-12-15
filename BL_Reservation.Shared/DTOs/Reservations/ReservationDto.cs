using BL_Reservation.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Reservation.Shared.DTOs.Reservations
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public ReservationStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public int UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;

        public int ResourceId { get; set; }
        public string ResourceName { get; set; } = string.Empty;
        public ResourceType ResourceType { get; set; }

        public int? RecurrenceRuleId { get; set; }
        public RecurrenceRuleDto? RecurrenceRule { get; set; }
    }
}
