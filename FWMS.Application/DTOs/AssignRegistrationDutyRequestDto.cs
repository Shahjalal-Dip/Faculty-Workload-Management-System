using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.DTOs
{
    public class AssignRegistrationDutyRequestDto
    {
        public int FacultyId { get; set; }
        public int SemesterId { get; set; }
        public string DutyTitle { get; set; } = string.Empty;
        public DateTime DutyDate { get; set; } = DateTime.Today;
        public string TimeSlot { get; set; } = "09:00 AM - 01:00 PM";
        public decimal AllocatedHours { get; set; } = 4.0m;
        public string StationLocation { get; set; } = "CS Registration Station";
        public string DutyRole { get; set; } = "ADVISING_OFFICER";
        public string AssignedBy { get; set; } = "SYSTEM";
    }
}
