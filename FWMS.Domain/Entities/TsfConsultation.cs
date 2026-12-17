using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Domain.Entities
{
    public class TsfConsultation
    {
        public int TsfId { get; set; }
        public int FacultyId { get; set; }
        public string FacultyName { get; set; } = string.Empty;
        public string FacultyCode { get; set; } = string.Empty;
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public string DayOfWeek { get; set; } = string.Empty;
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public decimal DurationHours { get; set; }
        public string RoomNo { get; set; } = string.Empty;
        public string SlotType { get; set; } = "TSF"; // TSF, OPEN_CONSULTATION, REMEDIAL, ACADEMIC_MENTORING
        public int MaxCapacity { get; set; } = 10;
        public string Status { get; set; } = "ACTIVE";
        public DateTime CreatedAt { get; set; }
    }
}
