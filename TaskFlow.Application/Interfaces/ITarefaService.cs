using TaskFlow.Application.DTOs;

namespace TaskFlow.Application.Interfaces;

public interface ITarefaService
{
    Task<IEnumerable<TarefaResponse>> ObterTodasAsync(CancellationToken cancellationToken = default);
    Task<TarefaResponse> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TarefaResponse> CriarAsync(CriarTarefaRequest request, CancellationToken cancellationToken = default);
    Task<TarefaResponse> AtualizarAsync(Guid id, AtualizarTarefaRequest request, CancellationToken cancellationToken = default);
    Task<TarefaResponse> AlterarStatusAsync(Guid id, AlterarStatusTarefaRequest request, CancellationToken cancellationToken = default);
    Task ExcluirAsync(Guid id, CancellationToken cancellationToken = default);
}