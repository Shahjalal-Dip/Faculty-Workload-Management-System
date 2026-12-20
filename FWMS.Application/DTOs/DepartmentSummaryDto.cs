using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.DTOs
{
    public class DepartmentSummaryDto
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; } = string.Empty;
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public int TotalActiveFaculty { get; set; }
        public decimal TotalAssignedHours { get; set; }
        public decimal TotalTsfHours { get; set; }
        public decimal AverageLoadPerFaculty { get; set; }
        public List<FacultyWorkloadItemDto> FacultyList { get; set; } = new();
    }
}
