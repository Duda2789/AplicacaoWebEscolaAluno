using EscolaApi.DTOs;

namespace EscolaApi.Services;

public interface IAuthService
{
    Task<AuthResponseDTO> LoginAsync(LoginDTO dto);
    Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto);
}