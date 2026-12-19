using FWMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.IRepositories
{
    public interface IWorkloadPolicyRepository
    {
        Task<List<WorkloadPolicy>> GetAllAsync();
        Task<WorkloadPolicy?> GetByDesignationAsync(string designation);
        Task<bool> SaveAsync(WorkloadPolicy policy);
    }
}
