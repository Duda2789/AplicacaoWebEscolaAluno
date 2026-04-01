using EscolaApi.DTOs;

namespace EscolaApi.Services;

public interface IAlunoService
{
    Task<IEnumerable<AlunoResponseDTO>> ObterTodosAsync();
    Task<AlunoResponseDTO?> ObterPorIdAsync(int id);
    Task<AlunoResponseDTO> CriarAsync(AlunoDTO dto);
    Task<AlunoResponseDTO> AtualizarAsync(int id, AlunoDTO dto);
    Task DeletarAsync(int id);
}