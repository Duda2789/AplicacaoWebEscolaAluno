using EscolaApi.Models;
using EscolaApi.Repositories;

namespace EscolaApi.Tests.Fakes;

public class FakeAlunoRepository : IAlunoRepository
{
    private readonly List<Aluno> _alunos = [];
    private int _nextId = 1;

    public Task<IEnumerable<Aluno>> ObterTodosAsync()
        => Task.FromResult<IEnumerable<Aluno>>(_alunos.OrderBy(a => a.Nome).ToList());

    public Task<Aluno?> ObterPorIdAsync(int id)
        => Task.FromResult(_alunos.FirstOrDefault(a => a.Id == id));

    public Task<Aluno?> ObterPorEmailAsync(string email)
        => Task.FromResult(_alunos.FirstOrDefault(a => a.Email == email));

    public Task<Aluno?> ObterPorCpfAsync(string cpf)
        => Task.FromResult(_alunos.FirstOrDefault(a => a.CPF == cpf));

    public Task<Aluno> CriarAsync(Aluno aluno)
    {
        aluno.Id = _nextId++;
        aluno.DataCriacao = DateTime.UtcNow;
        _alunos.Add(aluno);
        return Task.FromResult(aluno);
    }

    public Task<Aluno> AtualizarAsync(Aluno aluno)
    {
        var index = _alunos.FindIndex(a => a.Id == aluno.Id);
        _alunos[index] = aluno;
        return Task.FromResult(aluno);
    }

    public Task DeletarAsync(Aluno aluno)
    {
        _alunos.Remove(aluno);
        return Task.CompletedTask;
    }
}