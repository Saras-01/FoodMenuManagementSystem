using FoodMenuAPI.Data;
using FoodMenuAPI.DTOs;
using FoodMenuAPI.Models;
using FoodMenuAPI.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FoodMenuAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<AdminUser> _passwordHasher;

        public AuthService(
            ApplicationDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            _passwordHasher = new PasswordHasher<AdminUser>();
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
        {
            string email = dto.Email.Trim();

            var admin = _context.AdminUsers
                .FirstOrDefault(a => a.Email == email);

            if (admin == null)
                return null;

            var passwordResult = _passwordHasher.VerifyHashedPassword(
                admin,
                admin.PasswordHash,
                dto.Password
            );

            if (passwordResult == PasswordVerificationResult.Failed)
                return null;

            var jwtSettings = _configuration.GetSection("Jwt");

            string secretKey = jwtSettings["Key"]!;

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)
            );

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
                new Claim(ClaimTypes.Email, admin.Email),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new LoginResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Email = admin.Email
            };
        }
    }
}