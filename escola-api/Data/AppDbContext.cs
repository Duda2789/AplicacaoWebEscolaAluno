using EscolaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EscolaApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Aluno> Alunos { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aluno>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.Nome).IsRequired().HasMaxLength(150);
            e.Property(a => a.Email).IsRequired().HasMaxLength(150);
            e.Property(a => a.CPF).IsRequired().HasMaxLength(14);
            e.Property(a => a.Telefone).HasMaxLength(20);
            e.HasIndex(a => a.CPF).IsUnique();
            e.HasIndex(a => a.Email).IsUnique();
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.Nome).IsRequired().HasMaxLength(150);
            e.Property(u => u.Email).IsRequired().HasMaxLength(150);
            e.HasIndex(u => u.Email).IsUnique();
        });
    }
}
