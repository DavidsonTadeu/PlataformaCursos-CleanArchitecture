using MediatR;
using Microsoft.EntityFrameworkCore;
using PlataformaCursos.Application.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace PlataformaCursos.Application.Features.Cursos.Commands;

public class DeleteCursoCommandHandler : IRequestHandler<DeleteCursoCommand, Unit>
{
    private readonly IAppDbContext _context;

    public DeleteCursoCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(DeleteCursoCommand request, CancellationToken cancellationToken)
    {
        // 1. Busca o curso
        var curso = await _context.Cursos
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (curso == null)
        {
            throw new Exception($"Curso com ID {request.Id} não encontrado.");
        }

        // 2. Remove o curso do contexto
        _context.Cursos.Remove(curso);

        // 3. Salva a remoção no banco
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}