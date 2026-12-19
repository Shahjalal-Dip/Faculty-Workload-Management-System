using FWMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.IRepositories
{
    public interface IFacultyRepository
    {
        Task<List<Faculty>> GetAllAsync(int? deptId = null);
        Task<Faculty?> GetByIdAsync(int id);
        Task<bool> CreateAsync(Faculty faculty);
        Task<bool> UpdateAsync(Faculty faculty);
    }
}
