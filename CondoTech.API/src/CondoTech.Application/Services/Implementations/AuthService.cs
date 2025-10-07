using CondoTech.Application.DTOs.Auth;
using CondoTech.Application.Services.Interfaces;
using CondoTech.Infrastructure.Repositories.Interfaces;
using CondoTech.Infrastructure.Identity;
using CondoTech.Domain.Entities;
using CondoTech.Domain.Enums;

namespace CondoTech.Application.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly JwtService _jwtService;
    private readonly PasswordHasher _passwordHasher;

    public AuthService(
        IUsuarioRepository usuarioRepository,
        JwtService jwtService,
        PasswordHasher passwordHasher)
    {
        _usuarioRepository = usuarioRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        var usuario = await _usuarioRepository.GetByEmailAsync(request.Email);
        
        if (usuario == null || !_passwordHasher.VerifyPassword(request.Password, usuario.PasswordHash))
        {
            throw new UnauthorizedAccessException("Email ou senha inválidos");
        }

        var token = _jwtService.GenerateToken(usuario);
        var expiresAt = DateTime.UtcNow.AddHours(24);

        usuario.UltimoAcesso = DateTime.UtcNow;
        await _usuarioRepository.UpdateAsync(usuario);

        return new LoginResponseDto
        {
            Token = token,
            RefreshToken = Guid.NewGuid().ToString(),
            ExpiresAt = expiresAt,
            User = new UserInfoDto
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Tipo = usuario.Tipo.ToString(),
                CondominioId = usuario.CondominioId
            }
        };
    }

    public async Task<LoginResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var existingUser = await _usuarioRepository.GetByEmailAsync(request.Email);
        if (existingUser != null)
        {
            throw new InvalidOperationException("Email já cadastrado");
        }

        var usuario = new Usuario
        {
            Nome = request.Nome,
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            Telefone = request.Telefone,
            Cpf = request.Cpf,
            CondominioId = request.CondominioId,
            Tipo = TipoUsuario.Morador
        };

        await _usuarioRepository.AddAsync(usuario);

        return await LoginAsync(new LoginRequestDto
        {
            Email = request.Email,
            Password = request.Password
        });
    }

    public Task<bool> ValidateTokenAsync(string token)
    {
        return Task.FromResult(_jwtService.ValidateToken(token));
    }

    public Task LogoutAsync(Guid userId)
    {
        // Implementar lógica de logout se necessário (blacklist de tokens, etc)
        return Task.CompletedTask;
    }
}

