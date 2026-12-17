using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Domain.Entities
{
    public class CourseSection
    {
        public int SectionId { get; set; }
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public int SemesterId { get; set; }
        public string SemesterCode { get; set; } = string.Empty;
        public string SectionName { get; set; } = string.Empty;
        public string ClassRoom { get; set; } = string.Empty;
        public string ScheduleSlot { get; set; } = string.Empty;
        public int Capacity { get; set; }
    }
}
