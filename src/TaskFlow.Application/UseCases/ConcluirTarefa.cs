using TaskFlow.Application.Mappers;
using TaskFlow.Application.Models.Requests;
using TaskFlow.Application.Models.Responses.Base;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.UseCases;

public class ConcluirTarefa
{
    private readonly ITarefaRepository tarefaRepository;

    public ConcluirTarefa(ITarefaRepository tarefaRepository)
    {
        this.tarefaRepository = tarefaRepository;
    }

    public ResponseTarefa Concluir(RequestConcluirTarefa request)
    {
        var tarefa = tarefaRepository.Buscar(request.Id);

        if (tarefa == null)
            throw new NotFoundException("Tarefa nao encontrada");
        
        tarefa.Concluir();
        tarefaRepository.Salvar(tarefa);
        
        return TarefaMapper.MapearResponseTarefa(tarefa);
    }
}