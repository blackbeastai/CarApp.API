using CarApp.Application.DTOs;
using CarApp.Application.Interfaces.Repositories;
using CarApp.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text;

namespace CarApp.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repo;
        private readonly IConfiguration _config;
        public AuthService(IAuthRepository repo, IConfiguration config)
        {
            _repo = repo;
            _config = config;
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            try
            {
                // check dto
                if (string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Password))
                    throw new Exception("Username or password is empty");
                // find user by username
                var user = await _repo.GetByUsernameAsync(dto.Username);
                if (user is null) throw new Exception($"User {dto.Username} not found in database");

                if (string.IsNullOrEmpty(user.Password))
                    throw new Exception("Password is null in database");

                bool validPassword = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);

                if (!validPassword) return null;

                var token = GenerateToken(user.Username, user.Role);
                return new AuthResponseDto
                {
                    Token = token,
                    Username = user.Username,
                    Role = user.Role
                };
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                // You might want to log ex.Message or the entire exception
                return null; // Return null to indicate login failure
            }
        }

        private string GenerateToken(string username, string role)
        {
            try
            {
                // Claims are pieces of info baked into the token
                // Angular reads these to know who the user is
                // and what role they have
                var claims = new[]
                {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti,
                      Guid.NewGuid().ToString())
        };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddHours(double.Parse(_config["Jwt:ExpiryHours"]!)),
                    signingCredentials: creds
                    );
                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex) 
            {
                return null;
            }
        }
    }
}
