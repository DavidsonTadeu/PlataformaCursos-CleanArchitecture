using MediatR;
using System;

namespace PlataformaCursos.Application.Features.Cursos.Commands;

// Para deletar, só precisamos do ID
public record DeleteCursoCommand(Guid Id) : IRequest<Unit>;