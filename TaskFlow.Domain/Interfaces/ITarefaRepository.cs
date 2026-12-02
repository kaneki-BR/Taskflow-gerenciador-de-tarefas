using TaskFlow.Domain.Entities;

namespace TaskFlow.Domain.Interfaces;

public interface ITarefaRepository
{
    Task<IEnumerable<Tarefa>> ObterTodasAsync(CancellationToken cancellationToken = default);
    Task<Tarefa?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Tarefa tarefa, CancellationToken cancellationToken = default);
    void Atualizar(Tarefa tarefa);
    Task<int> SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}