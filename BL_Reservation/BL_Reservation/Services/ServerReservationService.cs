using BL_Reservation.Data;
using BL_Reservation.Entities;
using BL_Reservation.Shared.DTOs.Reservations;
using BL_Reservation.Shared.Enums;
using BL_Reservation.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

public class ServerReservationService(AppDbContext dbContext) : IReservationService
{
    public async Task<List<ReservationDto>> GetReservationsByDateRangeAsync(DateTime rangeStart, DateTime rangeEnd, int? resourceId = null)
    {
        var query = dbContext.Reservations
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Resource)
            .Include(r => r.RecurrenceRule)
            .Where(r => r.Status != ReservationStatus.Cancelled && r.Status != ReservationStatus.Rejected)
            .Where(r => r.StartTime < rangeEnd && r.EndTime > rangeStart);

        if (resourceId.HasValue)
        {
            query = query.Where(r => r.ResourceId == resourceId.Value);
        }

        var items = await query
            .OrderBy(r => r.StartTime)
            .ToListAsync();

        return items.Select(MapToDto).ToList();
    }

    public async Task<List<ReservationDto>> GetUserReservationsAsync(int userId)
    {
        var items = await dbContext.Reservations
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Resource)
            .Include(r => r.RecurrenceRule)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync();

        return items.Select(MapToDto).ToList();
    }

    public async Task<List<ReservationDto>> GetAllReservationsAsync()
    {
        var items = await dbContext.Reservations
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Resource)
            .Include(r => r.RecurrenceRule)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync();

        return items.Select(MapToDto).ToList();
    }

    public async Task<BookingResultDto> CreateReservationAsync(int userId, CreateReservationDto dto)
    {
        if (dto.EndTime <= dto.StartTime)
        {
            return BookingResultDto.Failure("End time must be after start time.");
        }

        if (DateOnly.FromDateTime(dto.StartTime) != DateOnly.FromDateTime(dto.EndTime))
        {
            return BookingResultDto.Failure("Bookings must start and end on the same calendar day.");
        }

        var resource = await dbContext.Resources
            .Include(r => r.OperatingHours)
            .FirstOrDefaultAsync(r => r.Id == dto.ResourceId);

        if (resource is null)
        {
            return BookingResultDto.Failure("Selected resource does not exist.");
        }

        if (!resource.IsActive)
        {
            return BookingResultDto.Failure("This resource is currently inactive and cannot be booked.");
        }

        // 1. Generate all time slots (single or recurring)
        var occurrences = GenerateOccurrences(dto);
        if (occurrences.Count == 0)
        {
            return BookingResultDto.Failure("No valid dates were generated for this booking.");
        }

        // 2. Validate against resource operating hours
        var scheduleErrors = ValidateOperatingHours(resource, occurrences);
        if (scheduleErrors.Count > 0)
        {
            return BookingResultDto.Failure("One or more time slots fall outside resource operating hours.", scheduleErrors);
        }

        // 3. Detect conflicts against existing active reservations
        DateTime minStart = occurrences.Min(o => o.Start);
        DateTime maxEnd = occurrences.Max(o => o.End);

        var existingBookings = await dbContext.Reservations
            .AsNoTracking()
            .Where(r => r.ResourceId == dto.ResourceId)
            .Where(r => r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Pending)
            .Where(r => r.StartTime < maxEnd && r.EndTime > minStart)
            .ToListAsync();

        var conflicts = new List<string>();
        foreach (var (slotStart, slotEnd) in occurrences)
        {
            var overlapping = existingBookings.FirstOrDefault(b => slotStart < b.EndTime && slotEnd > b.StartTime);
            if (overlapping is not null)
            {
                conflicts.Add($"{slotStart:yyyy-MM-dd HH:mm} - {slotEnd:HH:mm} conflicts with '{overlapping.Title}' ({overlapping.StartTime:HH:mm} - {overlapping.EndTime:HH:mm}).");
            }
        }

        if (conflicts.Count > 0)
        {
            return BookingResultDto.Failure("Booking conflict detected.", conflicts);
        }

        // 4. Persist recurrence rule (if applicable) and reservations
        RecurrenceRule? recurrenceRule = null;
        if (dto.IsRecurring && dto.Recurrence is not null)
        {
            recurrenceRule = new RecurrenceRule
            {
                Frequency = dto.Recurrence.Frequency,
                Interval = dto.Recurrence.Interval,
                EndDate = dto.Recurrence.EndDate,
                CreatedAt = DateTime.UtcNow
            };
            dbContext.RecurrenceRules.Add(recurrenceRule);
        }

        var newReservations = occurrences.Select(slot => new Reservation
        {
            Title = dto.Title,
            Notes = dto.Notes,
            StartTime = slot.Start,
            EndTime = slot.End,
            Status = ReservationStatus.Confirmed,
            UserId = userId,
            ResourceId = dto.ResourceId,
            RecurrenceRule = recurrenceRule,
            CreatedAt = DateTime.UtcNow
        }).ToList();

        dbContext.Reservations.AddRange(newReservations);
        await dbContext.SaveChangesAsync();

        // Reload navigation properties for DTO mapping
        var createdIds = newReservations.Select(r => r.Id).ToList();
        var savedItems = await dbContext.Reservations
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Resource)
            .Include(r => r.RecurrenceRule)
            .Where(r => createdIds.Contains(r.Id))
            .OrderBy(r => r.StartTime)
            .ToListAsync();

        return BookingResultDto.Success(savedItems.Select(MapToDto).ToList());
    }

    public async Task<bool> UpdateReservationStatusAsync(int reservationId, ReservationStatus newStatus)
    {
        var reservation = await dbContext.Reservations.FindAsync(reservationId);
        if (reservation is null)
        {
            return false;
        }

        reservation.Status = newStatus;
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CancelReservationAsync(int reservationId, bool cancelEntireSeries = false)
    {
        var reservation = await dbContext.Reservations.FindAsync(reservationId);
        if (reservation is null)
        {
            return false;
        }

        if (cancelEntireSeries && reservation.RecurrenceRuleId.HasValue)
        {
            var seriesItems = await dbContext.Reservations
                .Where(r => r.RecurrenceRuleId == reservation.RecurrenceRuleId.Value)
                .Where(r => r.StartTime >= DateTime.UtcNow && r.Status != ReservationStatus.Cancelled)
                .ToListAsync();

            foreach (var item in seriesItems)
            {
                item.Status = ReservationStatus.Cancelled;
            }
        }
        else
        {
            reservation.Status = ReservationStatus.Cancelled;
        }

        await dbContext.SaveChangesAsync();
        return true;
    }

    private static List<(DateTime Start, DateTime End)> GenerateOccurrences(CreateReservationDto dto)
    {
        var list = new List<(DateTime Start, DateTime End)>();
        TimeSpan duration = dto.EndTime - dto.StartTime;

        if (!dto.IsRecurring || dto.Recurrence is null)
        {
            list.Add((dto.StartTime, dto.EndTime));
            return list;
        }

        DateTime currentStart = dto.StartTime;
        DateOnly endDate = dto.Recurrence.EndDate;
        int interval = Math.Max(1, dto.Recurrence.Interval);
        const int maxOccurrences = 365;

        while (DateOnly.FromDateTime(currentStart) <= endDate && list.Count < maxOccurrences)
        {
            list.Add((currentStart, currentStart.Add(duration)));

            currentStart = dto.Recurrence.Frequency switch
            {
                RecurrenceFrequency.Daily => currentStart.AddDays(interval),
                RecurrenceFrequency.Weekly => currentStart.AddDays(7 * interval),
                RecurrenceFrequency.Monthly => currentStart.AddMonths(interval),
                _ => currentStart.AddDays(7 * interval)
            };
        }

        return list;
    }

    private static List<string> ValidateOperatingHours(Resource resource, List<(DateTime Start, DateTime End)> occurrences)
    {
        var errors = new List<string>();
        if (!resource.OperatingHours.Any())
        {
            return errors;
        }

        foreach (var (slotStart, slotEnd) in occurrences)
        {
            var daySchedule = resource.OperatingHours.FirstOrDefault(oh => oh.DayOfWeek == slotStart.DayOfWeek);
            if (daySchedule is null || daySchedule.IsClosed)
            {
                errors.Add($"{slotStart:yyyy-MM-dd} ({slotStart.DayOfWeek}): Resource is closed on this day.");
                continue;
            }

            var requestedStart = TimeOnly.FromDateTime(slotStart);
            var requestedEnd = TimeOnly.FromDateTime(slotEnd);

            if (requestedStart < daySchedule.OpenTime || requestedEnd > daySchedule.CloseTime)
            {
                errors.Add($"{slotStart:yyyy-MM-dd} ({requestedStart:HH:mm} - {requestedEnd:HH:mm}): Outside operating hours ({daySchedule.OpenTime:HH:mm} - {daySchedule.CloseTime:HH:mm}).");
            }
            return errors;
        }
        return errors;
    }
    private static ReservationDto MapToDto(Reservation r)
    {
        return new ReservationDto
        {
            Id = r.Id,
            Title = r.Title,
            Notes = r.Notes,
            StartTime = r.StartTime,
            EndTime = r.EndTime,
            Status = r.Status,
            CreatedAt = r.CreatedAt,
            UserId = r.UserId,
            UserFullName = $"{r.User.FirstName} {r.User.LastName}".Trim(),
            UserEmail = r.User.Email,
            ResourceId = r.ResourceId,
            ResourceName = r.Resource.Name,
            ResourceType = r.Resource.Type,
            RecurrenceRuleId = r.RecurrenceRuleId,
            RecurrenceRule = r.RecurrenceRule is null ? null : new RecurrenceRuleDto
            {
                Id = r.RecurrenceRule.Id,
                Frequency = r.RecurrenceRule.Frequency,
                Interval = r.RecurrenceRule.Interval,
                EndDate = r.RecurrenceRule.EndDate
            }
        };
    }
}

