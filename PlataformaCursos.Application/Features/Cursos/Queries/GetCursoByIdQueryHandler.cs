using MediatR;
using Microsoft.EntityFrameworkCore;
using PlataformaCursos.Application.Interfaces;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PlataformaCursos.Application.Features.Cursos.Queries;

public class GetCursoByIdQueryHandler : IRequestHandler<GetCursoByIdQuery, CursoResponseDto>
{
    private readonly IAppDbContext _context;

    public GetCursoByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<CursoResponseDto> Handle(GetCursoByIdQuery request, CancellationToken cancellationToken)
    {
        // 1. Buscamos o curso no banco usando o ID
        var curso = await _context.Cursos
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        // 2. Se não encontrar, podemos retornar nulo ou lançar um erro
        if (curso == null)
        {
            // (Para um projeto real, você criaria uma exceção customizada)
            return null;
        }

        // 3. Mapeamos os dados da entidade "Curso" (do Domain)
        //    para o nosso "CursoResponseDto" (de retorno)
        var cursoDto = new CursoResponseDto(
            curso.Id,
            curso.Titulo,
            curso.Descricao,
            curso.Preco,
            curso.Publicado,
            curso.Modulos.ToList() // Convertemos o IReadOnlyList para List
        );

        // 4. Retornamos o DTO
        return cursoDto;
    }
}