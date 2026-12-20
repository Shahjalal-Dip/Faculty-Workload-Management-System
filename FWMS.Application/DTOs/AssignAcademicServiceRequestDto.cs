using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.DTOs
{
    public class AssignAcademicServiceRequestDto
    {
        public int FacultyId { get; set; }
        public int SemesterId { get; set; }
        public string ServiceCategory { get; set; } = "CAPSTONE_PROJECT";
        public string ActivityName { get; set; } = string.Empty;
        public string RoleDescription { get; set; } = "Primary Supervisor";
        public int StudentCount { get; set; } = 4;
        public decimal WeeklyCreditHours { get; set; } = 2.0m;
        public string AssignedBy { get; set; } = "SYSTEM";
    }
}
