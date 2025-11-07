using MediatR;
using System;

namespace PlataformaCursos.Application.Features.Cursos.Queries;

// Esta é a Query. Ela precisa do ID do curso que queremos buscar.
// Ela implementa IRequest, mas o que ela retorna?
// Vamos criar um "DTO" (Data Transfer Object) para a resposta.
public record GetCursoByIdQuery(Guid Id) : IRequest<CursoResponseDto>;

// Este é o DTO. É uma classe simples que representa os dados
// que vamos devolver para quem chamou a API.
public record CursoResponseDto(
    Guid Id,
    string Titulo,
    string Descricao,
    decimal Preco,
    bool Publicado,
    List<string> Modulos
);