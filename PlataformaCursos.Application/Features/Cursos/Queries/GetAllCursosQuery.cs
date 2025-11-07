using MediatR;
using System.Collections.Generic;

namespace PlataformaCursos.Application.Features.Cursos.Queries;

// Esta query não precisa de parâmetros, pois quer "todos"
// Ela retorna uma Lista do nosso DTO que já existe
public record GetAllCursosQuery() : IRequest<List<CursoResponseDto>>;