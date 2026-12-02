using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Repositories;

public class TarefaRepository : ITarefaRepository
{
    private readonly TaskFlowDbContext _context;

    public TarefaRepository(TaskFlowDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Tarefa>> ObterTodasAsync(CancellationToken cancellationToken = default)
    {
        // AsNoTracking evita sobrecarga de rastreamento em consultas apenas de leitura
        return await _context.Tarefas
            .AsNoTracking()
            .OrderByDescending(t => t.Prioridade)
            .ThenBy(t => t.DataCriacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<Tarefa?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Tarefas
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task AdicionarAsync(Tarefa tarefa, CancellationToken cancellationToken = default)
    {
        await _context.Tarefas.AddAsync(tarefa, cancellationToken);
    }

    public void Atualizar(Tarefa tarefa)
    {
        _context.Tarefas.Update(tarefa);
    }

    public async Task<int> SalvarAlteracoesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}