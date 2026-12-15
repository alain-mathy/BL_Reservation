using BL_Reservation.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Reservation.Shared.DTOs.Reservations
{
    public class RecurrenceRuleDto
    {
        public int Id { get; set; }

        [Required]
        public RecurrenceFrequency Frequency { get; set; } = RecurrenceFrequency.Weekly;

        [Range(1, 52, ErrorMessage = "Interval must be between 1 and 52.")]
        public int Interval { get; set; } = 1;

        [Required(ErrorMessage = "Recurrence end date is required.")]
        public DateOnly EndDate { get; set; }
    }
}
