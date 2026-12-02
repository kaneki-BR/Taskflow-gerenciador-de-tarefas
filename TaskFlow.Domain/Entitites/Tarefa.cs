using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities;

public class Tarefa
{
    public Guid Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public PrioridadeTarefa Prioridade { get; private set; }
    public StatusTarefa Status { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime? DataConclusao { get; private set; }
    public bool Ativo { get; private set; }

    // Construtor vazio protegido exigido pelo Entity Framework Core
    protected Tarefa() { }

    public Tarefa(string titulo, string? descricao, PrioridadeTarefa prioridade)
    {
        ValidarTitulo(titulo);

        Id = Guid.NewGuid();
        Titulo = titulo.Trim();
        Descricao = descricao?.Trim();
        Prioridade = prioridade;
        Status = StatusTarefa.Pendente;
        DataCriacao = DateTime.UtcNow;
        Ativo = true;
    }

    public void AtualizarDetalhes(string titulo, string? descricao, PrioridadeTarefa prioridade)
    {
        if (!Ativo)
            throw new InvalidOperationException("Não é possível editar uma tarefa inativa.");

        ValidarTitulo(titulo);

        Titulo = titulo.Trim();
        Descricao = descricao?.Trim();
        Prioridade = prioridade;
    }

    public void AlterarStatus(StatusTarefa novoStatus)
    {
        if (!Ativo)
            throw new InvalidOperationException("Não é possível alterar o status de uma tarefa inativa.");

        if (Status == StatusTarefa.Concluida && novoStatus == StatusTarefa.Pendente)
            throw new InvalidOperationException("Uma tarefa já concluída não pode voltar diretamente para pendente.");

        Status = novoStatus;
        DataConclusao = novoStatus == StatusTarefa.Concluida ? DateTime.UtcNow : null;
    }

    public void Desativar()
    {
        Ativo = false;
    }

    private static void ValidarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("O título da tarefa é obrigatório.", nameof(titulo));

        if (titulo.Trim().Length < 3 || titulo.Trim().Length > 120)
            throw new ArgumentException("O título deve ter entre 3 e 120 caracteres.", nameof(titulo));
    }
}