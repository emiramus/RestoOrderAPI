using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RestoOrderAPI.Application.DTOs.Auth;
using RestoOrderAPI.Application.DTOs.Users;
using RestoOrderAPI.Application.Interfaces;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Core.Enums;
using RestoOrderAPI.Core.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RestoOrderAPI.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUserRepository userRepository,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email);

        if (user == null)
            return null;

        var passwordHash = PasswordHasher.Hash(dto.Password);

        if (user.PasswordHash != passwordHash)
            return null;

        return new AuthResponseDto
        {
            Email = user.Email,
            Role = user.Role.ToString(),
            Token = GenerateToken(user)
        };
    }

    public async Task<AuthResponseDto> RegisterAsync(CreateUserDto dto)
    {
        var existingUser = await _userRepository.GetByEmailAsync(dto.Email);

        if (existingUser != null)
            throw new InvalidOperationException("Email already exists.");

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PasswordHash = PasswordHasher.Hash(dto.Password),
            Role = UserRole.Customer
        };

        await _userRepository.AddAsync(user);

        return new AuthResponseDto
        {
            Email = user.Email,
            Role = user.Role.ToString(),
            Token = GenerateToken(user)
        };
    }

    private string GenerateToken(User user)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}