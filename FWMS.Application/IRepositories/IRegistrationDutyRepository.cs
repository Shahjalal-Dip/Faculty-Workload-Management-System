using FWMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.IRepositories
{
    public interface IRegistrationDutyRepository
    {
        Task<List<RegistrationDuty>> GetAllAsync(int? semesterId = null, int? facultyId = null);
        Task<RegistrationDuty?> GetByIdAsync(int id);
        Task<(bool Success, string Message, int DutyId)> AssignViaProcedureAsync(
            int facultyId, int semesterId, string title, DateTime date, string slot,
            decimal hours, string station, string role, string assignedBy);
        Task<bool> DeleteAsync(int id);
        Task<decimal> GetRegistrationHoursViaFunctionAsync(int facultyId, int semesterId);
    }
}
