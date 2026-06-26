using TaskFlow.Application.Mappers;
using TaskFlow.Application.Models.Requests;
using TaskFlow.Application.Models.Responses.Base;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.UseCases;

public class CadastrarTarefa
{
    private readonly ITarefaRepository tarefaRepository;

    public CadastrarTarefa(ITarefaRepository tarefaRepository)
    {
        this.tarefaRepository = tarefaRepository;
    }

    public ResponseTarefa Cadastrar(RequestCadastrarTarefa request)
    {
        var tarefa = Tarefa.Criar(request.Titulo, request.Descricao);
        
        tarefaRepository.Cadastrar(tarefa);
        
        return TarefaMapper.MapearResponseTarefa(tarefa);
    }
}