using EscolaApi.Data;
using EscolaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EscolaApi.Repositories;

public class AlunoRepository : IAlunoRepository
{
    private readonly AppDbContext _context;

    public AlunoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Aluno>> ObterTodosAsync()
        => await _context.Alunos.OrderBy(a => a.Nome).ToListAsync();

    public async Task<Aluno?> ObterPorIdAsync(int id)
        => await _context.Alunos.FindAsync(id);

    public async Task<Aluno?> ObterPorEmailAsync(string email)
        => await _context.Alunos.FirstOrDefaultAsync(a => a.Email == email);

    public async Task<Aluno?> ObterPorCpfAsync(string cpf)
        => await _context.Alunos.FirstOrDefaultAsync(a => a.CPF == cpf);

    public async Task<Aluno> CriarAsync(Aluno aluno)
    {
        _context.Alunos.Add(aluno);
        await _context.SaveChangesAsync();
        return aluno;
    }

    public async Task<Aluno> AtualizarAsync(Aluno aluno)
    {
        _context.Alunos.Update(aluno);
        await _context.SaveChangesAsync();
        return aluno;
    }

    public async Task DeletarAsync(Aluno aluno)
    {
        _context.Alunos.Remove(aluno);
        await _context.SaveChangesAsync();
    }
}
