using Microsoft.EntityFrameworkCore;
using PlataformaCursos.Application.Interfaces; // <-- Adicionado
using PlataformaCursos.Domain;
using System.Reflection;

namespace PlataformaCursos.Infrastructure.Persistence;

// A classe implementa o contrato (Interface)
public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // O DbSet cumpre a exigência da interface
    public DbSet<Curso> Cursos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica as configurações (ex: CursoConfiguration)
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }
}