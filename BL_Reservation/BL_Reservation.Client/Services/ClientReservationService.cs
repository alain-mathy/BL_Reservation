using BL_Reservation.Shared.DTOs.Reservations;
using BL_Reservation.Shared.Enums;
using BL_Reservation.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Reservation.Client.Services
{
    public class ClientReservationService(HttpClient httpClient) : IReservationService
    {
        public async Task<List<ReservationDto>> GetReservationsByDateRangeAsync(DateTime rangeStart, DateTime rangeEnd, int? resourceId = null)
        {
            string url = $"api/reservations/range?start={Uri.EscapeDataString(rangeStart.ToString("O"))}&end={Uri.EscapeDataString(rangeEnd.ToString("O"))}";
            if (resourceId.HasValue)
            {
                url += $"&resourceId={resourceId.Value}";
            }

            return await httpClient.GetFromJsonAsync<List<ReservationDto>>(url) ?? [];
        }

        public async Task<List<ReservationDto>> GetUserReservationsAsync(int userId)
        {
            // Note: Server controller resolves userId from authenticated claims via api/reservations/my
            return await httpClient.GetFromJsonAsync<List<ReservationDto>>("api/reservations/my") ?? [];
        }

        public async Task<List<ReservationDto>> GetAllReservationsAsync()
        {
            return await httpClient.GetFromJsonAsync<List<ReservationDto>>("api/reservations") ?? [];
        }

        public async Task<BookingResultDto> CreateReservationAsync(int userId, CreateReservationDto dto)
        {
            var response = await httpClient.PostAsJsonAsync("api/reservations", dto);
            var result = await response.Content.ReadFromJsonAsync<BookingResultDto>();

            return result ?? BookingResultDto.Failure("An unexpected error occurred while creating the booking.");
        }

        public async Task<bool> UpdateReservationStatusAsync(int reservationId, ReservationStatus newStatus)
        {
            var response = await httpClient.PatchAsJsonAsync($"api/reservations/{reservationId}/status", newStatus);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> CancelReservationAsync(int reservationId, bool cancelEntireSeries = false)
        {
            var response = await httpClient.PatchAsync($"api/reservations/{reservationId}/cancel?entireSeries={cancelEntireSeries.ToString().ToLowerInvariant()}", null);
            return response.IsSuccessStatusCode;
        }
    }
}
