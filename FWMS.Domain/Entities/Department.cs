using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Domain.Entities
{
    public class Department
    {
        public int DeptId { get; set; }
        public string DeptCode { get; set; } = string.Empty;
        public string DeptName { get; set; } = string.Empty;
        public string OfficeLocation { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
