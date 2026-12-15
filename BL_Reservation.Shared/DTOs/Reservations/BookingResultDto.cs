using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Reservation.Shared.DTOs.Reservations
{
    public class BookingResultDto
    {
        public bool Succeeded { get; set; }
        public string? ErrorMessage { get; set; }
        public List<string> Conflicts { get; set; } = [];
        public List<ReservationDto> CreatedReservations { get; set; } = [];

        public static BookingResultDto Success(List<ReservationDto> created) =>
            new() { Succeeded = true, CreatedReservations = created };

        public static BookingResultDto Failure(string errorMessage, List<string>? conflicts = null) =>
            new() { Succeeded = false, ErrorMessage = errorMessage, Conflicts = conflicts ?? [] };
    }
}
