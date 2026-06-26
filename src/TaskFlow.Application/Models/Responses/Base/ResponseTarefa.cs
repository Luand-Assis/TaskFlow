using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Models.Responses.Base;

public record ResponseTarefa(
    Guid Id,
    string Titulo,
    string? Descricao,
    EStatusTarefa Status,
    DateTime DataCriacao,
    DateTime DataAtualizacao
);