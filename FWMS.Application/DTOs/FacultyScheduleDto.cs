using FWMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.DTOs
{
    public class FacultyScheduleDto
    {
        public Faculty Faculty { get; set; } = new();
        public Semester Semester { get; set; } = new();
        public decimal TotalWeeklyHours { get; set; }    // Teaching contact hours
        public decimal TsfHours { get; set; }            // TSF / Student consultation hours
        public decimal RegistrationHours { get; set; }   // Advising / Registration duty hours
        public decimal ServiceHours { get; set; }        // Capstone/Thesis & Committee hours
        public decimal TotalInstitutionalHours { get; set; } // Grand Total
        public decimal StandardMaxHours { get; set; }
        public decimal OverloadCeilingHours { get; set; }
        public decimal RemainingCapacity { get; set; }
        public string WorkloadStatus { get; set; } = "BALANCED";
        public List<TeachingAssignment> Assignments { get; set; } = new();
        public List<TsfConsultation> TsfSlots { get; set; } = new();
        public List<RegistrationDuty> RegistrationDuties { get; set; } = new();
        public List<AcademicService> AcademicServices { get; set; } = new();
    }
}
