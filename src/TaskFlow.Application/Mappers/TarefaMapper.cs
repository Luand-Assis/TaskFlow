using TaskFlow.Application.Models.Requests;
using TaskFlow.Application.Models.Responses;
using TaskFlow.Application.Models.Responses.Base;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Mappers;

public class TarefaMapper
{
    public static ResponseTarefa MapearResponseTarefa(Tarefa tarefa)
    {
        return new ResponseTarefa(
            tarefa.Id,
            tarefa.Titulo,
            tarefa.Descricao,
            tarefa.Status,
            tarefa.DataCriacao,
            tarefa.DataAtualizacao
        );
    }
}