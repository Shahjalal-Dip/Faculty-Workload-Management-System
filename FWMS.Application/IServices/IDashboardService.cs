using FWMS.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.IServices
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetMetricsAsync();
    }
}
