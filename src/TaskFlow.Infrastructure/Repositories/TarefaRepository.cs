using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Infrastructure.Repositories;

public class TarefaRepository : ITarefaRepository
{
    private Dictionary<Guid, Tarefa> _tarefas = new Dictionary<Guid, Tarefa>();
    
    public Tarefa Cadastrar(Tarefa tarefa)
    {
        _tarefas.TryAdd(tarefa.Id, tarefa);
        return _tarefas[tarefa.Id];
    }

    public List<Tarefa> Listar()
    {
        return _tarefas.Values.ToList();
    }

    public Tarefa? Buscar(Guid id)
    {
        _tarefas.TryGetValue(id, out var tarefa);
        return tarefa;
    }

    public Tarefa Salvar(Tarefa tarefa)
    {
        var tarefaParaSalvar = tarefa;

        _tarefas[tarefa.Id] = tarefaParaSalvar;
        
        return _tarefas[tarefa.Id];
    }
}