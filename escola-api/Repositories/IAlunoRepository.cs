using EscolaApi.Models;

namespace EscolaApi.Repositories;

public interface IAlunoRepository
{
    Task<IEnumerable<Aluno>> ObterTodosAsync();
    Task<Aluno?> ObterPorIdAsync(int id);
    Task<Aluno?> ObterPorEmailAsync(string email);
    Task<Aluno?> ObterPorCpfAsync(string cpf);
    Task<Aluno> CriarAsync(Aluno aluno);
    Task<Aluno> AtualizarAsync(Aluno aluno);
    Task DeletarAsync(Aluno aluno);
}
