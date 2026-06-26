using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Domain.Entities;

public class Tarefa
{
    public Guid Id { get; private set; }
    public string Titulo { get; private set; } = null!;
    public string? Descricao { get; private set; }
    public EStatusTarefa Status { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime DataAtualizacao { get; private set; }
    
    private Tarefa() { }

    public static Tarefa Criar(string titulo, string? descricao)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new DomainException("Titulo e obrigatorio");
        
        if (titulo.Length > 100)
            throw new DomainException("Titulo deve conter maximo de 100 caracteres");

        return new Tarefa()
        {
            Id = Guid.NewGuid(),
            Titulo = titulo,
            Descricao = descricao,
            Status = EStatusTarefa.Pendente,
            DataCriacao = DateTime.UtcNow,
            DataAtualizacao = DateTime.UtcNow
        };
    }

    public void Concluir()
    {
        if (Status == EStatusTarefa.Concluida)
            throw new DomainException("Tarefa ja concluida");
        Status = EStatusTarefa.Concluida;
    }
}