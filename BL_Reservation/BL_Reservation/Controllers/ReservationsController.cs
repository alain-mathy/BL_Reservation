using BL_Reservation.Shared.DTOs.Reservations;
using BL_Reservation.Shared.Enums;
using BL_Reservation.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BL_Reservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReservationsController(IReservationService reservationService) : ControllerBase
    {
        [HttpGet("range")]
        public async Task<ActionResult<List<ReservationDto>>> GetByDateRange(
            [FromQuery] DateTime start,
            [FromQuery] DateTime end,
            [FromQuery] int? resourceId = null)
        {
            var items = await reservationService.GetReservationsByDateRangeAsync(start, end, resourceId);
            return Ok(items);
        }

        [HttpGet("my")]
        public async Task<ActionResult<List<ReservationDto>>> GetMyReservations()
        {
            if (!TryGetCurrentUserId(out int userId))
            {
                return Unauthorized();
            }

            var items = await reservationService.GetUserReservationsAsync(userId);
            return Ok(items);
        }

        [HttpGet]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<ActionResult<List<ReservationDto>>> GetAll()
        {
            var items = await reservationService.GetAllReservationsAsync();
            return Ok(items);
        }

        [HttpPost]
        public async Task<ActionResult<BookingResultDto>> Create([FromBody] CreateReservationDto dto)
        {
            if (!TryGetCurrentUserId(out int userId))
            {
                return Unauthorized();
            }

            var result = await reservationService.CreateReservationAsync(userId, dto);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] ReservationStatus newStatus)
        {
            var updated = await reservationService.UpdateReservationStatusAsync(id, newStatus);
            return updated ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id, [FromQuery] bool entireSeries = false)
        {
            if (!TryGetCurrentUserId(out int userId))
            {
                return Unauthorized();
            }

            // Verify ownership unless user is Admin
            if (!User.IsInRole(nameof(UserRole.Admin)))
            {
                var userBookings = await reservationService.GetUserReservationsAsync(userId);
                if (!userBookings.Any(b => b.Id == id))
                {
                    return Forbid();
                }
            }

            var cancelled = await reservationService.CancelReservationAsync(id, entireSeries);
            return cancelled ? NoContent() : NotFound();
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claim, out userId);
        }
    }
}
