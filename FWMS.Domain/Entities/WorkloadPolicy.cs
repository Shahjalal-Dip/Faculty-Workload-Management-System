using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Domain.Entities
{
    public class WorkloadPolicy
    {
        public int PolicyId { get; set; }
        public string Designation { get; set; } = string.Empty;
        public decimal MinWeeklyHours { get; set; }
        public decimal MaxWeeklyHours { get; set; }
        public decimal OverloadLimitHours { get; set; }
        public decimal MinTsfHours { get; set; } = 5.0m;
        public decimal MaxTotalHours { get; set; } = 30.0m;
        public string EffectiveYear { get; set; } = "2026-2027";
    }
}
