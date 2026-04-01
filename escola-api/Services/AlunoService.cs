using EscolaApi.DTOs;
using EscolaApi.Models;
using EscolaApi.Repositories;

namespace EscolaApi.Services;

public class AlunoService : IAlunoService
{
    private readonly IAlunoRepository _repository;

    public AlunoService(IAlunoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<AlunoResponseDTO>> ObterTodosAsync()
    {
        var alunos = await _repository.ObterTodosAsync();
        return alunos.Select(MapToResponse);
    }

    public async Task<AlunoResponseDTO?> ObterPorIdAsync(int id)
    {
        var aluno = await _repository.ObterPorIdAsync(id);
        return aluno is null ? null : MapToResponse(aluno);
    }

    public async Task<AlunoResponseDTO> CriarAsync(AlunoDTO dto)
    {
        var emailExistente = await _repository.ObterPorEmailAsync(dto.Email);
        if (emailExistente is not null)
            throw new InvalidOperationException("E-mail já cadastrado.");

        var cpfExistente = await _repository.ObterPorCpfAsync(dto.CPF);
        if (cpfExistente is not null)
            throw new InvalidOperationException("CPF já cadastrado.");

        var aluno = new Aluno
        {
            Nome = dto.Nome,
            Email = dto.Email,
            CPF = dto.CPF,
            DataNascimento = dto.DataNascimento,
            Telefone = dto.Telefone
        };

        var criado = await _repository.CriarAsync(aluno);
        return MapToResponse(criado);
    }

    public async Task<AlunoResponseDTO> AtualizarAsync(int id, AlunoDTO dto)
    {
        var aluno = await _repository.ObterPorIdAsync(id)
            ?? throw new KeyNotFoundException("Aluno não encontrado.");

        var emailExistente = await _repository.ObterPorEmailAsync(dto.Email);
        if (emailExistente is not null && emailExistente.Id != id)
            throw new InvalidOperationException("E-mail já cadastrado por outro aluno.");

        var cpfExistente = await _repository.ObterPorCpfAsync(dto.CPF);
        if (cpfExistente is not null && cpfExistente.Id != id)
            throw new InvalidOperationException("CPF já cadastrado por outro aluno.");

        aluno.Nome = dto.Nome;
        aluno.Email = dto.Email;
        aluno.CPF = dto.CPF;
        aluno.DataNascimento = dto.DataNascimento;
        aluno.Telefone = dto.Telefone;

        var atualizado = await _repository.AtualizarAsync(aluno);
        return MapToResponse(atualizado);
    }

    public async Task DeletarAsync(int id)
    {
        var aluno = await _repository.ObterPorIdAsync(id)
            ?? throw new KeyNotFoundException("Aluno não encontrado.");
        await _repository.DeletarAsync(aluno);
    }

    private static AlunoResponseDTO MapToResponse(Aluno aluno) => new()
    {
        Id = aluno.Id,
        Nome = aluno.Nome,
        Email = aluno.Email,
        CPF = aluno.CPF,
        DataNascimento = aluno.DataNascimento,
        Telefone = aluno.Telefone,
        DataCriacao = aluno.DataCriacao
    };
}
