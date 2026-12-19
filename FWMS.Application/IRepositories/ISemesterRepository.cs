using FWMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.IRepositories
{
    public interface ISemesterRepository
    {
        Task<List<Semester>> GetAllAsync();
        Task<Semester?> GetCurrentAsync();
        Task<Semester?> GetByIdAsync(int id);
    }
}
