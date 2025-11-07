using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PlataformaCursos.Domain;

namespace PlataformaCursos.Application.Interfaces;

// Este é o "Contrato"
// Ele define *o que* o Application precisa que o banco de dados faça,
// sem saber *como* ele faz.
public interface IAppDbContext
{
    // Precisamos de acesso à tabela de Cursos
    DbSet<Curso> Cursos { get; }

    // Precisamos da habilidade de salvar mudanças
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}