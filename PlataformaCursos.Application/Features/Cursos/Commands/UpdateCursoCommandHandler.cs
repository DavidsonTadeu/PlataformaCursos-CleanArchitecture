using MediatR;
using Microsoft.EntityFrameworkCore;
using PlataformaCursos.Application.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace PlataformaCursos.Application.Features.Cursos.Commands;

public class UpdateCursoCommandHandler : IRequestHandler<UpdateCursoCommand, Unit>
{
    private readonly IAppDbContext _context;

    public UpdateCursoCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateCursoCommand request, CancellationToken cancellationToken)
    {
        // 1. Busca o curso existente no banco
        var curso = await _context.Cursos
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        // 2. Se não encontrar, lança um erro (ou retorna falha)
        if (curso == null)
        {
            // Em um projeto real, crie uma Exceção customizada
            throw new Exception($"Curso com ID {request.Id} não encontrado.");
        }

        // 3. --- USANDO O DOMAIN ---
        // Não fazemos "curso.Preco = request.Preco"
        // Nós usamos o método de negócio para garantir as regras!
        curso.AlterarPreco(request.Preco);

        // (Você pode criar métodos no Domain para alterar Título e Descrição também)
        // Por enquanto, vamos alterar direto (mas o ideal é ter métodos)
        // curso.AlterarTitulo(request.Titulo); 

        // 4. Salva as mudanças
        await _context.SaveChangesAsync(cancellationToken);

        // 5. Retorna "void"
        return Unit.Value;
    }
}