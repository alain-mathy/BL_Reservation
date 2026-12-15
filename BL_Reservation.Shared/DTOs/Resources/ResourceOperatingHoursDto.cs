using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Reservation.Shared.DTOs.Resources
{
    public class ResourceOperatingHoursDto
    {
        public int Id { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly OpenTime { get; set; } = new(8, 0);
        public TimeOnly CloseTime { get; set; } = new(18, 0);
        public bool IsClosed { get; set; } = false;
    }
}
