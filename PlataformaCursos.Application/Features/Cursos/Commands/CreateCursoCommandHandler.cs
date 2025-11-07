using MediatR;
using PlataformaCursos.Application.Interfaces; // <-- Corrigido
using PlataformaCursos.Domain;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace PlataformaCursos.Application.Features.Cursos.Commands;

// Esta classe implementa IRequestHandler
// Ela diz: "Eu sei como manipular um 'CreateCursoCommand' e retornar um 'Guid'"
public class CreateCursoCommandHandler : IRequestHandler<CreateCursoCommand, Guid>
{
    // Usamos a Interface (Contrato)
    private readonly IAppDbContext _context;

    // Pedimos a Interface no construtor
    public CreateCursoCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    // Esta é a lógica principal.
    public async Task<Guid> Handle(CreateCursoCommand command, CancellationToken cancellationToken)
    {
        // USANDO O DOMAIN: Criamos um novo Curso
        var curso = new Curso(
            Guid.NewGuid(),
            command.Titulo,
            command.Descricao,
            command.Preco
        );

        // USANDO O INFRASTRUCTURE (através da interface): Adicionamos ao DbContext
        await _context.Cursos.AddAsync(curso, cancellationToken);

        // Salvamos as mudanças no banco de dados
        await _context.SaveChangesAsync(cancellationToken);

        // Retornamos o ID do curso
        return curso.Id;
    }
}