namespace TaskFlow.Application.Models.Requests;

public record RequestCadastrarTarefa(
    string Titulo,
    string? Descricao
);