using EscolaApi.DTOs;
using EscolaApi.Models;
using EscolaApi.Services;
using EscolaApi.Tests.Fakes;
using Xunit;

namespace EscolaApi.Tests.Services;

public class AlunoServiceTests
{
    private AlunoService CriarService(FakeAlunoRepository? repo = null)
        => new(repo ?? new FakeAlunoRepository());

    private AlunoDTO AlunoValido(string email = "joao@email.com", string cpf = "111.111.111-11") => new()
    {
        Nome = "João Silva",
        Email = email,
        CPF = cpf,
        DataNascimento = new DateTime(2000, 1, 1),
        Telefone = "11999999999"
    };

    [Fact]
    public async Task ObterTodosAsync_DeveRetornarListaVazia_QuandoNaoHaAlunos()
    {
        var service = CriarService();

        var resultado = await service.ObterTodosAsync();

        Assert.Empty(resultado);
    }

    [Fact]
    public async Task ObterTodosAsync_DeveRetornarTodosOsAlunos()
    {
        var repo = new FakeAlunoRepository();
        var service = CriarService(repo);

        await service.CriarAsync(AlunoValido("a@email.com", "111.111.111-11"));
        await service.CriarAsync(AlunoValido("b@email.com", "222.222.222-22"));

        var resultado = await service.ObterTodosAsync();

        Assert.Equal(2, resultado.Count());
    }

    [Fact]
    public async Task ObterTodosAsync_DeveRetornarAlunosOrdenadosPorNome()
    {
        var repo = new FakeAlunoRepository();
        var service = CriarService(repo);

        var dto1 = AlunoValido("z@email.com", "111.111.111-11");
        dto1.Nome = "Zara";
        var dto2 = AlunoValido("a@email.com", "222.222.222-22");
        dto2.Nome = "Ana";

        await service.CriarAsync(dto1);
        await service.CriarAsync(dto2);

        var resultado = await service.ObterTodosAsync();

        Assert.Equal("Ana", resultado.First().Nome);
    }

    [Fact]
    public async Task ObterPorIdAsync_DeveRetornarAluno_QuandoIdExiste()
    {
        var repo = new FakeAlunoRepository();
        var service = CriarService(repo);
        var criado = await service.CriarAsync(AlunoValido());

        var resultado = await service.ObterPorIdAsync(criado.Id);

        Assert.NotNull(resultado);
        Assert.Equal(criado.Id, resultado.Id);
    }

    [Fact]
    public async Task ObterPorIdAsync_DeveRetornarNull_QuandoIdNaoExiste()
    {
        var service = CriarService();

        var resultado = await service.ObterPorIdAsync(999);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task CriarAsync_DeveCriarAluno_ComDadosValidos()
    {
        var service = CriarService();
        var dto = AlunoValido();

        var resultado = await service.CriarAsync(dto);

        Assert.NotNull(resultado);
        Assert.True(resultado.Id > 0);
        Assert.Equal(dto.Nome, resultado.Nome);
        Assert.Equal(dto.Email, resultado.Email);
        Assert.Equal(dto.CPF, resultado.CPF);
    }

    [Fact]
    public async Task CriarAsync_DeveLancarExcecao_QuandoEmailJaCadastrado()
    {
        var repo = new FakeAlunoRepository();
        var service = CriarService(repo);
        await service.CriarAsync(AlunoValido("repetido@email.com", "111.111.111-11"));

        var dtoComEmailRepetido = AlunoValido("repetido@email.com", "222.222.222-22");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CriarAsync(dtoComEmailRepetido));
    }

    [Fact]
    public async Task CriarAsync_DeveLancarExcecao_QuandoCpfJaCadastrado()
    {
        var repo = new FakeAlunoRepository();
        var service = CriarService(repo);
        await service.CriarAsync(AlunoValido("a@email.com", "111.111.111-11"));

        var dtoComCpfRepetido = AlunoValido("b@email.com", "111.111.111-11");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CriarAsync(dtoComCpfRepetido));
    }

    [Fact]
    public async Task AtualizarAsync_DeveAtualizarAluno_QuandoDadosSaoValidos()
    {
        var repo = new FakeAlunoRepository();
        var service = CriarService(repo);
        var criado = await service.CriarAsync(AlunoValido());

        var dtoAtualizado = AlunoValido();
        dtoAtualizado.Nome = "João Atualizado";

        var resultado = await service.AtualizarAsync(criado.Id, dtoAtualizado);

        Assert.Equal("João Atualizado", resultado.Nome);
        Assert.Equal(criado.Id, resultado.Id);
    }

    [Fact]
    public async Task AtualizarAsync_DeveLancarExcecao_QuandoAlunoNaoExiste()
    {
        var service = CriarService();

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.AtualizarAsync(999, AlunoValido()));
    }

    [Fact]
    public async Task AtualizarAsync_DeveLancarExcecao_QuandoEmailPertenceAOutroAluno()
    {
        var repo = new FakeAlunoRepository();
        var service = CriarService(repo);

        await service.CriarAsync(AlunoValido("a@email.com", "111.111.111-11"));
        var segundo = await service.CriarAsync(AlunoValido("b@email.com", "222.222.222-22"));

        var dto = AlunoValido("a@email.com", "222.222.222-22");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AtualizarAsync(segundo.Id, dto));
    }

    [Fact]
    public async Task AtualizarAsync_DeveLancarExcecao_QuandoCpfPertenceAOutroAluno()
    {
        var repo = new FakeAlunoRepository();
        var service = CriarService(repo);

        await service.CriarAsync(AlunoValido("a@email.com", "111.111.111-11"));
        var segundo = await service.CriarAsync(AlunoValido("b@email.com", "222.222.222-22"));

        var dto = AlunoValido("b@email.com", "111.111.111-11");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AtualizarAsync(segundo.Id, dto));
    }

    [Fact]
    public async Task AtualizarAsync_DevePermitir_ManterMesmoEmailECpfDoProprioAluno()
    {
        var repo = new FakeAlunoRepository();
        var service = CriarService(repo);
        var criado = await service.CriarAsync(AlunoValido());

        var dto = AlunoValido();
        dto.Nome = "Nome Novo";

        var resultado = await service.AtualizarAsync(criado.Id, dto);

        Assert.Equal("Nome Novo", resultado.Nome);
    }

    [Fact]
    public async Task DeletarAsync_DeveDeletarAluno_QuandoIdExiste()
    {
        var repo = new FakeAlunoRepository();
        var service = CriarService(repo);
        var criado = await service.CriarAsync(AlunoValido());

        await service.DeletarAsync(criado.Id);

        var resultado = await service.ObterPorIdAsync(criado.Id);
        Assert.Null(resultado);
    }

    [Fact]
    public async Task DeletarAsync_DeveLancarExcecao_QuandoAlunoNaoExiste()
    {
        var service = CriarService();

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.DeletarAsync(999));
    }
}