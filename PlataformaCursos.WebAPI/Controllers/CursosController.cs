using MediatR;
using Microsoft.AspNetCore.Mvc;
using PlataformaCursos.Application.Features.Cursos.Commands;
using PlataformaCursos.Application.Features.Cursos.Queries;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PlataformaCursos.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")] // Rota base: /api/cursos
public class CursosController : ControllerBase
{
    // 1. Precisamos do MediatR para "despachar" os comandos e queries
    private readonly IMediator _mediator;

    // 2. Recebemos o MediatR via Injeção de Dependência
    public CursosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // --- CREATE (POST) ---
    [HttpPost] // POST /api/cursos
    public async Task<IActionResult> Create(CreateCursoCommand command)
    {
        var cursoId = await _mediator.Send(command);

        // Retorna HTTP 201 (Created) apontando para o novo recurso
        return CreatedAtAction(nameof(GetById), new { id = cursoId }, cursoId);
    }

    // --- READ ALL (GET) ---
    [HttpGet] // GET /api/cursos
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllCursosQuery();
        var cursos = await _mediator.Send(query);
        return Ok(cursos); // Retorna HTTP 200 (OK) com a lista
    }

    // --- READ BY ID (GET) ---
    [HttpGet("{id}")] // GET /api/cursos/GUID_DO_CURSO
    public async Task<IActionResult> GetById(Guid id)
    {
        // Criamos a Query com o ID vindo da URL
        var query = new GetCursoByIdQuery(id);

        // Enviamos a Query para o MediatR
        var curso = await _mediator.Send(query);

        // Se não encontrar, retorna 404
        if (curso == null)
        {
            return NotFound();
        }

        // Se encontrar, retorna 200 (OK) com o curso
        return Ok(curso);
    }

    // --- UPDATE (PUT) ---
    [HttpPut("{id}")] // PUT /api/cursos/GUID_DO_CURSO
    public async Task<IActionResult> Update(Guid id, UpdateCursoCommand command)
    {
        // Garante que o ID da rota seja o mesmo do comando no corpo
        if (id != command.Id)
        {
            return BadRequest("O ID da rota não coincide com o ID do comando.");
        }

        await _mediator.Send(command);
        return NoContent(); // Retorna HTTP 204 (Sucesso, sem conteúdo)
    }

    // --- DELETE (DELETE) ---
    [HttpDelete("{id}")] // DELETE /api/cursos/GUID_DO_CURSO
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteCursoCommand(id);
        await _mediator.Send(command);
        return NoContent(); // Retorna HTTP 204 (Sucesso, sem conteúdo)
    }
}