using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Domain.Entities
{
    public class AcademicService
    {
        public int ServiceId { get; set; }
        public int FacultyId { get; set; }
        public string FacultyName { get; set; } = string.Empty;
        public string FacultyCode { get; set; } = string.Empty;
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public string ServiceCategory { get; set; } = string.Empty; // THESIS_SUPERVISION, CAPSTONE_PROJECT, COMMITTEE_DUTY, ADMIN_COORDINATOR
        public string ActivityName { get; set; } = string.Empty;
        public string RoleDescription { get; set; } = string.Empty;
        public int StudentCount { get; set; }
        public decimal WeeklyCreditHours { get; set; }
        public string Status { get; set; } = "APPROVED";
        public DateTime CreatedAt { get; set; }
    }
}
