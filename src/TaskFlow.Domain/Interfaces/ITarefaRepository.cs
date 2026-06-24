using TaskFlow.Domain.Entities;

namespace TaskFlow.Domain.Interfaces;

public interface ITarefaRepository
{
    Tarefa Cadastrar(Tarefa tarefa);
    List<Tarefa> Listar();
    Tarefa? Buscar(Guid id);
    Tarefa Salvar(Tarefa tarefa);
}