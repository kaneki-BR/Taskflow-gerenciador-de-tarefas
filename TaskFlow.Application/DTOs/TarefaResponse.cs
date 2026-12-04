using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs;

public record TarefaResponse(
    Guid Id,
    string Titulo,
    string? Descricao,
    PrioridadeTarefa Prioridade,
    StatusTarefa Status,
    DateTime DataCriacao,
    DateTime? DataConclusao
)
{
    public static TarefaResponse DeEntidade(Tarefa tarefa) => new(
        tarefa.Id,
        tarefa.Titulo,
        tarefa.Descricao,
        tarefa.Prioridade,
        tarefa.Status,
        tarefa.DataCriacao,
        tarefa.DataConclusao
    );
}