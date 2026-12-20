using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.DTOs
{
    public class AssignLoadRequestDto
    {
        public int FacultyId { get; set; }
        public int SectionId { get; set; }
        public decimal AssignedHoursWeekly { get; set; }
        public string AssignmentRole { get; set; } = "PRIMARY_INSTRUCTOR";
        public string AssignedBy { get; set; } = "SYSTEM";
    }
}
