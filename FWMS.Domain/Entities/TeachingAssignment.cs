using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Domain.Entities
{
    public class TeachingAssignment
    {
        public int AssignmentId { get; set; }
        public int FacultyId { get; set; }
        public string FacultyName { get; set; } = string.Empty;
        public string FacultyCode { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public int SectionId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public string SectionName { get; set; } = string.Empty;
        public string ClassRoom { get; set; } = string.Empty;
        public string ScheduleSlot { get; set; } = string.Empty;
        public decimal AssignedHoursWeekly { get; set; }
        public string AssignmentRole { get; set; } = "PRIMARY_INSTRUCTOR";
        public DateTime AssignmentDate { get; set; }
        public string Status { get; set; } = "APPROVED";
    }
}
