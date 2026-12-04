using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TarefasController : ControllerBase
{
    private readonly ITarefaService _tarefaService;

    public TarefasController(ITarefaService tarefaService)
    {
        _tarefaService = tarefaService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TarefaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TarefaResponse>>> ObterTodas(CancellationToken cancellationToken)
    {
        var tarefas = await _tarefaService.ObterTodasAsync(cancellationToken);
        return Ok(tarefas);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TarefaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TarefaResponse>> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var tarefa = await _tarefaService.ObterPorIdAsync(id, cancellationToken);
        return Ok(tarefa);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TarefaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TarefaResponse>> Criar(
        [FromBody] CriarTarefaRequest request,
        CancellationToken cancellationToken)
    {
        var criada = await _tarefaService.CriarAsync(request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TarefaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TarefaResponse>> Atualizar(
        Guid id,
        [FromBody] AtualizarTarefaRequest request,
        CancellationToken cancellationToken)
    {
        var atualizada = await _tarefaService.AtualizarAsync(id, request, cancellationToken);
        return Ok(atualizada);
    }

    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(TarefaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TarefaResponse>> AlterarStatus(
        Guid id,
        [FromBody] AlterarStatusTarefaRequest request,
        CancellationToken cancellationToken)
    {
        var atualizada = await _tarefaService.AlterarStatusAsync(id, request, cancellationToken);
        return Ok(atualizada);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken cancellationToken)
    {
        await _tarefaService.ExcluirAsync(id, cancellationToken);
        return NoContent();
    }
}