using CondoTech.Application.DTOs.Auth;

namespace CondoTech.Application.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
    Task<LoginResponseDto> RegisterAsync(RegisterRequestDto request);
    Task<bool> ValidateTokenAsync(string token);
    Task LogoutAsync(Guid userId);
}

