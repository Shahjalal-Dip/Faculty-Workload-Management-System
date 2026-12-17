using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Domain.Entities
{
    public class RegistrationDuty
    {
        public int DutyId { get; set; }
        public int FacultyId { get; set; }
        public string FacultyName { get; set; } = string.Empty;
        public string FacultyCode { get; set; } = string.Empty;
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public string DutyTitle { get; set; } = string.Empty;
        public DateTime DutyDate { get; set; }
        public string TimeSlot { get; set; } = string.Empty;
        public decimal AllocatedHours { get; set; }
        public string StationLocation { get; set; } = string.Empty;
        public string DutyRole { get; set; } = "ADVISING_OFFICER"; // ADVISING_OFFICER, PREREQUISITE_VERIFIER, REGISTRATION_INCHARGE, PROBATION_COUNSELOR
        public string Status { get; set; } = "ASSIGNED";
        public DateTime CreatedAt { get; set; }
    }
}
