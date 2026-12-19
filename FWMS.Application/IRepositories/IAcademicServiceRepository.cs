using FWMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.IRepositories
{
    public interface IAcademicServiceRepository
    {
        Task<List<AcademicService>> GetAllAsync(int? semesterId = null, int? facultyId = null);
        Task<AcademicService?> GetByIdAsync(int id);
        Task<bool> CreateAsync(AcademicService service);
        Task<bool> DeleteAsync(int id);
        Task<decimal> GetServiceHoursViaFunctionAsync(int facultyId, int semesterId);
    }
}
