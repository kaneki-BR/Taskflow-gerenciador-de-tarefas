using System.ComponentModel.DataAnnotations;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs;

public record AtualizarTarefaRequest(
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "O título deve ter entre 3 e 120 caracteres.")]
    string Titulo,

    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
    string? Descricao,

    [EnumDataType(typeof(PrioridadeTarefa), ErrorMessage = "Prioridade inválida.")]
    PrioridadeTarefa Prioridade
);