using FWMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.DTOs
{
    public class DashboardDto
    {
        public int TotalDepartments { get; set; }
        public int TotalFaculty { get; set; }
        public int TotalCourses { get; set; }
        public int TotalSections { get; set; }
        public int TotalAssignments { get; set; }
        public decimal TotalWeeklyHours { get; set; }
        public decimal TotalTsfHours { get; set; }
        public decimal TotalRegistrationHours { get; set; }
        public decimal TotalServiceHours { get; set; }
        public int TotalOverloads { get; set; }
        public string CurrentSemesterName { get; set; } = string.Empty;
        public List<TeachingAssignment> RecentAssignments { get; set; } = new();
        public List<FacultyWorkloadItemDto> OverloadedFaculty { get; set; } = new();
    }
}
