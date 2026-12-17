using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Domain.Entities
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public decimal CreditHours { get; set; }
        public decimal ContactHoursWeekly { get; set; }
        public string CourseType { get; set; } = "THEORY";
        public int DeptId { get; set; }
        public string DeptCode { get; set; } = string.Empty;
    }
}
