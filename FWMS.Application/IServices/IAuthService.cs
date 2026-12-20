using FWMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FWMS.Application.IServices
{
    public interface IAuthService
    {
        Task<AppUser?> AuthenticateAsync(string username, string password);
        Task<List<AppUser>> GetAllUsersAsync();
        Task<bool> CreateUserAsync(AppUser user);
    }
}
