using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        Task<User> CreateAccount(User user);
        Task<User?> GetUserByEmail(string email);
        Task<User?> GetUserById(int id);
    }
}
