using BL_Reservation.Shared.DTOs.Reservations;
using BL_Reservation.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Reservation.Shared.Interfaces
{
    public interface IReservationService
    {
        // Used by the interactive calendar to fetch bookings in a date range
        Task<List<ReservationDto>> GetReservationsByDateRangeAsync(DateTime rangeStart, DateTime rangeEnd, int? resourceId = null);

        // Used by "My Bookings" page
        Task<List<ReservationDto>> GetUserReservationsAsync(int userId);

        // Used by Admin "All Bookings" page
        Task<List<ReservationDto>> GetAllReservationsAsync();

        // Creates a single or recurring reservation after validating operating hours and conflicts
        Task<BookingResultDto> CreateReservationAsync(int userId, CreateReservationDto dto);

        // Updates status (Confirmed, Cancelled, Rejected)
        Task<bool> UpdateReservationStatusAsync(int reservationId, ReservationStatus newStatus);

        // Cancels a single occurrence or an entire recurring series
        Task<bool> CancelReservationAsync(int reservationId, bool cancelEntireSeries = false);
    }
}
