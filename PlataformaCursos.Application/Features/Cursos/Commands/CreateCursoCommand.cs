using MediatR;
using System;

namespace PlataformaCursos.Application.Features.Cursos.Commands;

// 1. Define os dados que chegam (o "comando")
// 2. Usamos 'record' por ser imutável e prático
// 3. 'IRequest<Guid>' significa: "Este comando, quando executado,
//    deve retornar um Guid (o ID do novo curso)"
public record CreateCursoCommand(
    string Titulo,
    string Descricao,
    decimal Preco
) : IRequest<Guid>;