using FWMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.IRepositories
{
    public interface ITsfConsultationRepository
    {
        Task<List<TsfConsultation>> GetAllAsync(int? semesterId = null, int? facultyId = null);
        Task<TsfConsultation?> GetByIdAsync(int id);
        Task<(bool Success, string Message, int TsfId)> AssignViaProcedureAsync(
            int facultyId, int semesterId, string day, string start, string end,
            decimal duration, string room, string type, string assignedBy);
        Task<bool> DeleteAsync(int id);
        Task<decimal> GetWeeklyTsfHoursViaFunctionAsync(int facultyId, int semesterId);
    }
}
