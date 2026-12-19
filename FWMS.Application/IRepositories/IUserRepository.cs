using FWMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.IRepositories
{
    public interface IUserRepository
    {
        Task<AppUser?> AuthenticateAsync(string username, string password);
        Task<List<AppUser>> GetAllAsync();
        Task<bool> CreateAsync(AppUser user);
    }
}
