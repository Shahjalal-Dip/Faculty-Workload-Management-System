using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Domain.Entities
{
    public class Faculty
    {
        public int FacultyId { get; set; }
        public string FacultyCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string Designation { get; set; } = string.Empty;
        public int DeptId { get; set; }
        public string DeptName { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public string Status { get; set; } = "ACTIVE";

        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
