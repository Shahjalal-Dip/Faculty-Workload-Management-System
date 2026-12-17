using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Domain.Entities
{
    public class AuditLog
    {
        public int LogId { get; set; }
        public string TableName { get; set; } = string.Empty;
        public string ActionType { get; set; } = string.Empty;
        public int RecordId { get; set; }
        public string ChangedBy { get; set; } = string.Empty;
        public DateTime ChangeDate { get; set; }
        public string Details { get; set; } = string.Empty;
    }
}
