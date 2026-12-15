using BL_Reservation.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Reservation.Shared.DTOs.Resources
{
    public class CreateOrUpdateResourceDto
    {
        [Required(ErrorMessage = "Resource name is required.")]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Resource type is required.")]
        public ResourceType Type { get; set; } = ResourceType.Room;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        [Range(1, 10000, ErrorMessage = "Capacity must be at least 1.")]
        public int? Capacity { get; set; }

        [MaxLength(200)]
        public string? Location { get; set; }

        [MaxLength(100)]
        public string? Identifier { get; set; }

        public bool IsActive { get; set; } = true;

        public List<ResourceOperatingHoursDto> OperatingHours { get; set; } = CreateDefaultSchedule();

        public static List<ResourceOperatingHoursDto> CreateDefaultSchedule()
        {
            // Order days starting from Monday to Sunday
            DayOfWeek[] orderedDays =
            [
                DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday,
            DayOfWeek.Saturday,
            DayOfWeek.Sunday
            ];

            return orderedDays
                .Select(day => new ResourceOperatingHoursDto
                {
                    DayOfWeek = day,
                    OpenTime = new TimeOnly(8, 0),
                    CloseTime = new TimeOnly(18, 0),
                    IsClosed = day is DayOfWeek.Saturday or DayOfWeek.Sunday
                })
                .ToList();
        }
    }
}
