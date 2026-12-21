using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RetailOrdering.API.DTOs.Auth;
using RetailOrderingAPI.Models;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository authRepo;
        private readonly IConfiguration config;

        public AuthService(IAuthRepository authRepo, IConfiguration config)
        {
            this.authRepo = authRepo;
            this.config = config;
        }

        async Task<AuthResponseDTO?> IAuthService.GetUserById(int id)
        {
            var user = await authRepo.GetUserById(id);
            if (user == null)
            {
                return null;
            }

            return new AuthResponseDTO
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Token = ""
            };
        }

        async Task<AuthResponseDTO?> IAuthService.Login(LoginDTO data)
        {
            if (string.IsNullOrWhiteSpace(data.Email) || string.IsNullOrWhiteSpace(data.Password))
            {
                return null;
            }

            var user = await authRepo.GetUserByEmail(data.Email.Trim());
            if (user != null)
            {
                if (user.PasswordHash == data.Password)
                {
                    return new AuthResponseDTO
                    {
                        UserId = user.UserId,
                        FullName = user.FullName,
                        Email = user.Email,
                        Role = user.Role,
                        Token = GenerateToken(user)
                    };
                }
            }

            return null;
        }

        async Task<AuthResponseDTO?> IAuthService.Register(RegisterDTO data)
        {
            if (string.IsNullOrWhiteSpace(data.FullName) ||
                string.IsNullOrWhiteSpace(data.Email) ||
                string.IsNullOrWhiteSpace(data.Password))
            {
                return null;
            }

            var existing = await authRepo.GetUserByEmail(data.Email.Trim());
            if (existing != null)
            {
                return null;
            }

            var user = new User
            {
                FullName = data.FullName.Trim(),
                Email = data.Email.Trim(),
                PasswordHash = data.Password,
                Role = "Customer"
            };

            var created = await authRepo.CreateAccount(user);

            return new AuthResponseDTO
            {
                UserId = created.UserId,
                FullName = created.FullName,
                Email = created.Email,
                Role = created.Role,
                Token = GenerateToken(created)
            };
        }

        private string GenerateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
