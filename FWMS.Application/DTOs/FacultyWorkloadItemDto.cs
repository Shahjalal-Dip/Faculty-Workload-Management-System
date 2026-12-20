using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.DTOs
{
    public class FacultyWorkloadItemDto
    {
        public int FacultyId { get; set; }
        public string FacultyCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string DepartmentCode { get; set; } = string.Empty;
        public decimal AssignedWeeklyHours { get; set; } // Teaching hours
        public decimal TsfHours { get; set; }            // TSF / Consultation hours
        public decimal RegistrationHours { get; set; }   // Student Advising & Registration duty hours
        public decimal ServiceHours { get; set; }        // Capstone/Thesis & Committee hours
        public decimal TotalInstitutionalHours { get; set; } // Grand Total
        public decimal MinWeeklyHours { get; set; }
        public decimal MaxWeeklyHours { get; set; }
        public decimal MinTsfHours { get; set; } = 5.0m;
        public decimal MaxTotalHours { get; set; } = 30.0m;
        public decimal OverloadLimitHours { get; set; }
        public decimal RemainingCapacity { get; set; }
        public string WorkloadStatus { get; set; } = "BALANCED"; // UNDERLOAD, BALANCED, PERMISSIBLE_OVERLOAD, CRITICAL_OVERLOAD
        public int SectionCount { get; set; }
    }
}
