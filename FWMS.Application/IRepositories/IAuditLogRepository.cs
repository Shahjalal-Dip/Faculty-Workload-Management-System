using FWMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.IRepositories
{
    public interface IAuditLogRepository
    {
        Task<List<AuditLog>> GetRecentLogsAsync(int limit = 50);
    }
}
