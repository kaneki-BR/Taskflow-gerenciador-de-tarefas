using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Services;

public class TarefaService : ITarefaService
{
    private readonly ITarefaRepository _repository;

    public TarefaService(ITarefaRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TarefaResponse>> ObterTodasAsync(CancellationToken cancellationToken = default)
    {
        var tarefas = await _repository.ObterTodasAsync(cancellationToken);
        return tarefas.Select(TarefaResponse.DeEntidade);
    }

    public async Task<TarefaResponse> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tarefa = await BuscarTarefaOuFalharAsync(id, cancellationToken);
        return TarefaResponse.DeEntidade(tarefa);
    }

    public async Task<TarefaResponse> CriarAsync(CriarTarefaRequest request, CancellationToken cancellationToken = default)
    {
        var tarefa = new Tarefa(request.Titulo, request.Descricao, request.Prioridade);

        await _repository.AdicionarAsync(tarefa, cancellationToken);
        await _repository.SalvarAlteracoesAsync(cancellationToken);

        return TarefaResponse.DeEntidade(tarefa);
    }

    public async Task<TarefaResponse> AtualizarAsync(Guid id, AtualizarTarefaRequest request, CancellationToken cancellationToken = default)
    {
        var tarefa = await BuscarTarefaOuFalharAsync(id, cancellationToken);

        tarefa.AtualizarDetalhes(request.Titulo, request.Descricao, request.Prioridade);

        _repository.Atualizar(tarefa);
        await _repository.SalvarAlteracoesAsync(cancellationToken);

        return TarefaResponse.DeEntidade(tarefa);
    }

    public async Task<TarefaResponse> AlterarStatusAsync(Guid id, AlterarStatusTarefaRequest request, CancellationToken cancellationToken = default)
    {
        var tarefa = await BuscarTarefaOuFalharAsync(id, cancellationToken);

        tarefa.AlterarStatus(request.Status);

        _repository.Atualizar(tarefa);
        await _repository.SalvarAlteracoesAsync(cancellationToken);

        return TarefaResponse.DeEntidade(tarefa);
    }

    public async Task ExcluirAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tarefa = await BuscarTarefaOuFalharAsync(id, cancellationToken);

        // Soft delete: marca como inativa sem apagar o registro histórico no Oracle
        tarefa.Desativar();

        _repository.Atualizar(tarefa);
        await _repository.SalvarAlteracoesAsync(cancellationToken);
    }

    private async Task<Tarefa> BuscarTarefaOuFalharAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _repository.ObterPorIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Tarefa com ID '{id}' não foi encontrada.");
    }
}