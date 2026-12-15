using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Reservation.Shared.DTOs.Reservations
{
    public class CreateReservationDto
    {
        [Required(ErrorMessage = "Resource is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid resource.")]
        public int ResourceId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Notes { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        public bool IsRecurring { get; set; }
        public RecurrenceRuleDto? Recurrence { get; set; }
    }
}
