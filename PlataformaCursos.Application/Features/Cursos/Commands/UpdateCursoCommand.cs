using MediatR;
using System;

namespace PlataformaCursos.Application.Features.Cursos.Commands;

// O comando "Update" precisa do ID do curso e dos novos dados
public record UpdateCursoCommand(
    Guid Id,
    string Titulo,
    string Descricao,
    decimal Preco
) : IRequest<Unit>; // Unit = "void"