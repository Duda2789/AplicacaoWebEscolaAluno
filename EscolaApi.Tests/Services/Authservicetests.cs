using EscolaApi.DTOs;
using EscolaApi.Services;
using EscolaApi.Tests.Fakes;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace EscolaApi.Tests.Services;

public class AuthServiceTests
{
    private AuthService CriarService(FakeUsuarioRepository? repo = null)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Jwt:Key", "chave-secreta-para-testes-unitarios-32chars" },
                { "Jwt:Issuer", "EscolaApi" },
                { "Jwt:Audience", "EscolaApiUsers" }
            })
            .Build();

        return new AuthService(repo ?? new FakeUsuarioRepository(), config);
    }

    private RegisterDTO RegistroValido(string email = "usuario@email.com") => new()
    {
        Nome = "Usuário Teste",
        Email = email,
        Senha = "senha123"
    };

    [Fact]
    public async Task RegisterAsync_DeveRegistrarUsuario_ComDadosValidos()
    {
        var service = CriarService();

        var resultado = await service.RegisterAsync(RegistroValido());

        Assert.NotNull(resultado);
        Assert.NotEmpty(resultado.Token);
        Assert.Equal("Usuário Teste", resultado.Nome);
        Assert.Equal("usuario@email.com", resultado.Email);
    }

    [Fact]
    public async Task RegisterAsync_DeveLancarExcecao_QuandoEmailJaCadastrado()
    {
        var repo = new FakeUsuarioRepository();
        var service = CriarService(repo);
        await service.RegisterAsync(RegistroValido("repetido@email.com"));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.RegisterAsync(RegistroValido("repetido@email.com")));
    }

    [Fact]
    public async Task RegisterAsync_DeveRetornarToken_AoRegistrar()
    {
        var service = CriarService();

        var resultado = await service.RegisterAsync(RegistroValido());

        Assert.False(string.IsNullOrWhiteSpace(resultado.Token));
    }

    [Fact]
    public async Task LoginAsync_DeveAutenticar_ComCredenciaisCorretas()
    {
        var repo = new FakeUsuarioRepository();
        var service = CriarService(repo);
        await service.RegisterAsync(RegistroValido());

        var resultado = await service.LoginAsync(new LoginDTO
        {
            Email = "usuario@email.com",
            Senha = "senha123"
        });

        Assert.NotNull(resultado);
        Assert.NotEmpty(resultado.Token);
    }

    [Fact]
    public async Task LoginAsync_DeveLancarExcecao_QuandoEmailNaoCadastrado()
    {
        var service = CriarService();

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.LoginAsync(new LoginDTO
            {
                Email = "inexistente@email.com",
                Senha = "qualquer"
            }));
    }

    [Fact]
    public async Task LoginAsync_DeveLancarExcecao_QuandoSenhaIncorreta()
    {
        var repo = new FakeUsuarioRepository();
        var service = CriarService(repo);
        await service.RegisterAsync(RegistroValido());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.LoginAsync(new LoginDTO
            {
                Email = "usuario@email.com",
                Senha = "senha-errada"
            }));
    }

    [Fact]
    public async Task LoginAsync_DeveRetornarDadosDoUsuario_AoAutenticar()
    {
        var repo = new FakeUsuarioRepository();
        var service = CriarService(repo);
        await service.RegisterAsync(RegistroValido());

        var resultado = await service.LoginAsync(new LoginDTO
        {
            Email = "usuario@email.com",
            Senha = "senha123"
        });

        Assert.Equal("Usuário Teste", resultado.Nome);
        Assert.Equal("usuario@email.com", resultado.Email);
    }
}