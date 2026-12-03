using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Persistence.Configurations;

public class TarefaConfiguration : IEntityTypeConfiguration<Tarefa>
{
    public void Configure(EntityTypeBuilder<Tarefa> builder)
    {
        builder.ToTable("TAREFAS");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .HasColumnName("ID")
            .ValueGeneratedNever(); // O Guid já é gerado no construtor da entidade

        builder.Property(t => t.Titulo)
            .HasColumnName("TITULO")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(t => t.Descricao)
            .HasColumnName("DESCRICAO")
            .HasMaxLength(500);

        builder.Property(t => t.Prioridade)
            .HasColumnName("PRIORIDADE")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(t => t.Status)
            .HasColumnName("STATUS")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(t => t.DataCriacao)
            .HasColumnName("DATA_CRIACAO")
            .IsRequired();

        builder.Property(t => t.DataConclusao)
            .HasColumnName("DATA_CONCLUSAO");

        builder.Property(t => t.Ativo)
            .HasColumnName("ATIVO")
            .HasColumnType("NUMBER(1)")
            .HasConversion<int>()
            .IsRequired();

        // Filtro global: consultas padrão ignoram automaticamente registros desativados (Soft Delete)
        builder.HasQueryFilter(t => t.Ativo);
    }
}