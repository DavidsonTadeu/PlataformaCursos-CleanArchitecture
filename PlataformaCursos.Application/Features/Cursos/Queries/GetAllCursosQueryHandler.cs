using MediatR;
using Microsoft.EntityFrameworkCore;
using PlataformaCursos.Application.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PlataformaCursos.Application.Features.Cursos.Queries;

// O Handler vai retornar uma Lista de DTOs
public class GetAllCursosQueryHandler : IRequestHandler<GetAllCursosQuery, List<CursoResponseDto>>
{
    private readonly IAppDbContext _context;

    public GetAllCursosQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CursoResponseDto>> Handle(GetAllCursosQuery request, CancellationToken cancellationToken)
    {
        // 1. Busca TODOS os cursos do banco
        var cursos = await _context.Cursos
            .AsNoTracking() // Otimização: não precisa rastrear mudanças, é só leitura
            .ToListAsync(cancellationToken);

        // 2. Mapeia a lista de Entidades "Curso" para uma lista de "DTOs"
        var cursosDto = cursos
            .Select(curso => new CursoResponseDto(
                curso.Id,
                curso.Titulo,
                curso.Descricao,
                curso.Preco,
                curso.Publicado,
                curso.Modulos.ToList()
            )).ToList();

        // 3. Retorna a lista de DTOs
        return cursosDto;
    }
}