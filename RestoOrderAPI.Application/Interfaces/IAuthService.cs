using RestoOrderAPI.Application.DTOs.Auth;
using RestoOrderAPI.Application.DTOs.Users;

namespace RestoOrderAPI.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(
        LoginDto dto);

    Task<AuthResponseDto> RegisterAsync(
        CreateUserDto dto);
}