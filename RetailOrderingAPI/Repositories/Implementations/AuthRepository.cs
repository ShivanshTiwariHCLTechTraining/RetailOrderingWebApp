using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Repositories.Implementations
{
    public class AuthRepository : IAuthRepository
    {
        private readonly RetailOrderingDbContext dbctxt;

        public AuthRepository(RetailOrderingDbContext dbctxt)
        {
            this.dbctxt = dbctxt;
        }

        async Task<User> IAuthRepository.CreateAccount(User user)
        {
            await dbctxt.Users.AddAsync(user);
            await dbctxt.SaveChangesAsync();
            return user;
        }

        async Task<User?> IAuthRepository.GetUserByEmail(string email)
        {
            return await dbctxt.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        async Task<User?> IAuthRepository.GetUserById(int id)
        {
            return await dbctxt.Users.FindAsync(id);
        }
    }
}
