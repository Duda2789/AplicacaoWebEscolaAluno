using EscolaApi.Models;
using EscolaApi.Repositories;

namespace EscolaApi.Tests.Fakes;

public class FakeUsuarioRepository : IUsuarioRepository
{
    private readonly List<Usuario> _usuarios = [];
    private int _nextId = 1;

    public Task<Usuario?> ObterPorEmailAsync(string email)
        => Task.FromResult(_usuarios.FirstOrDefault(u => u.Email == email));

    public Task<Usuario> CriarAsync(Usuario usuario)
    {
        usuario.Id = _nextId++;
        usuario.DataCriacao = DateTime.UtcNow;
        _usuarios.Add(usuario);
        return Task.FromResult(usuario);
    }
}