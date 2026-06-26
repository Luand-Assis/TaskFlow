using TaskFlow.Application.Mappers;
using TaskFlow.Application.Models.Responses.Base;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.UseCases;

public class ListarTarefa
{
    private readonly ITarefaRepository tarefaRepository;

    public ListarTarefa(ITarefaRepository tarefaRepository)
    {
        this.tarefaRepository = tarefaRepository;
    }

    public List<ResponseTarefa> Listar()
    {
        return tarefaRepository.Listar()
            .Select(t => TarefaMapper.MapearResponseTarefa(t))
            .ToList();
    }
}