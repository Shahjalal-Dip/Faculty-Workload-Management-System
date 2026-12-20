using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.DTOs
{
    public class AssignTsfRequestDto
    {
        public int FacultyId { get; set; }
        public int SemesterId { get; set; }
        public string DayOfWeek { get; set; } = "Sunday";
        public string StartTime { get; set; } = "10:00 AM";
        public string EndTime { get; set; } = "12:00 PM";
        public decimal DurationHours { get; set; } = 2.0m;
        public string RoomNo { get; set; } = "Room D-410";
        public string SlotType { get; set; } = "TSF";
        public string AssignedBy { get; set; } = "SYSTEM";
    }
}
