using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Domain.Entities
{
    public class AppUser
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "FACULTY"; // ADMIN, DEPT_HEAD, FACULTY
        public int? FacultyId { get; set; }
        public string? FacultyName { get; set; }
        public string IsActive { get; set; } = "Y";
        public DateTime CreatedAt { get; set; }
    }
}
