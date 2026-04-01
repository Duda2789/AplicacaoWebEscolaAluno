using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EscolaApi.DTOs;
using EscolaApi.Models;
using EscolaApi.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace EscolaApi.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _repository;
    private readonly IConfiguration _configuration;

    public AuthService(IUsuarioRepository repository, IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
    }

    public async Task<AuthResponseDTO> LoginAsync(LoginDTO dto)
    {
        var usuario = await _repository.ObterPorEmailAsync(dto.Email)
            ?? throw new UnauthorizedAccessException("E-mail ou senha inválidos.");

        if (!BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.Senha))
            throw new UnauthorizedAccessException("E-mail ou senha inválidos.");

        return new AuthResponseDTO
        {
            Token = GerarToken(usuario),
            Nome = usuario.Nome,
            Email = usuario.Email
        };
    }

    public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto)
    {
        var existente = await _repository.ObterPorEmailAsync(dto.Email);
        if (existente is not null)
            throw new InvalidOperationException("E-mail já cadastrado.");

        var usuario = new Usuario
        {
            Nome = dto.Nome,
            Email = dto.Email,
            Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha)
        };

        var criado = await _repository.CriarAsync(usuario);

        return new AuthResponseDTO
        {
            Token = GerarToken(criado),
            Nome = criado.Nome,
            Email = criado.Email
        };
    }

    private string GerarToken(Usuario usuario)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _configuration["Jwt:Key"]!));

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Name, usuario.Nome)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(4),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
