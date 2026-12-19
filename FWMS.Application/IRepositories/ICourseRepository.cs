using FWMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.IRepositories
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAllAsync(int? deptId = null);
        Task<Course?> GetByIdAsync(int id);
        Task<bool> CreateAsync(Course course);
    }
}
