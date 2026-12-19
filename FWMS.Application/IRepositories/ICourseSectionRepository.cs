using FWMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.IRepositories
{
    public interface ICourseSectionRepository
    {
        Task<List<CourseSection>> GetAllAsync(int? semesterId = null, int? courseId = null);
        Task<CourseSection?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CourseSection section);
    }
}
