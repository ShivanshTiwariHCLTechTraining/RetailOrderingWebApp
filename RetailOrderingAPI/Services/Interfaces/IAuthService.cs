using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrdering.API.DTOs.Auth;

namespace RetailOrdering.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDTO?> Register(RegisterDTO data);
        Task<AuthResponseDTO?> Login(LoginDTO data);
        Task<AuthResponseDTO?> GetUserById(int id);
    }
}
