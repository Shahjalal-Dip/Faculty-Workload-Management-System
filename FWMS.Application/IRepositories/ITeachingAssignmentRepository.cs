using FWMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.IRepositories
{
    public interface ITeachingAssignmentRepository
    {
        Task<List<TeachingAssignment>> GetAllAsync(int? semesterId = null, int? facultyId = null);
        Task<bool> DeleteAsync(int id);

        // Oracle PL/SQL Invocations
        Task<(bool Success, string Message)> AssignViaProcedureAsync(int facultyId, int sectionId, decimal hours, string role, string assignedBy);
        Task<decimal> GetWeeklyHoursViaFunctionAsync(int facultyId, int semesterId);
        Task<string> GetStatusViaFunctionAsync(int facultyId, int semesterId);
        Task<(bool IsValid, string Reason)> ValidateLoadViaPackageAsync(int facultyId, int semesterId, decimal extraHours);
        Task<(int TotalFaculty, decimal TotalHours, decimal AvgLoad)> GetDeptSummaryViaProcedureAsync(int deptId, int semesterId);

        // Real-World Composite Workload Invocations
        Task<decimal> GetCompositeWorkloadViaFunctionAsync(int facultyId, int semesterId);
        Task<string> GetCompositeStatusViaFunctionAsync(int facultyId, int semesterId);
        Task<(decimal TeachHrs, decimal TsfHrs, decimal RegHrs, decimal ServiceHrs, decimal TotalHrs, string Status)> GetFacultyBreakdownViaPackageAsync(int facultyId, int semesterId);
        Task<(bool IsValid, string Reason)> ValidateCompositeLoadViaPackageAsync(int facultyId, int semesterId, decimal extraTeach, decimal extraTsf, decimal extraService);
    }
}
