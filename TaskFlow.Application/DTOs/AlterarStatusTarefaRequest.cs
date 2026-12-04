using System.ComponentModel.DataAnnotations;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs;

public record AlterarStatusTarefaRequest(
    [EnumDataType(typeof(StatusTarefa), ErrorMessage = "Status inválido.")]
    StatusTarefa Status
);