using TpTodo.Models;
using TpTodo.ViewModels;

namespace TpTodo.Mappers
{
    public class TodoMapper
    {
        public static Todo GetTodoFromTodoAddVM(TodoAddVM vm)
        {
            Todo todo = new Todo();
            todo.DateLimite = vm.DateLimite;
            todo.Description = vm.Description;
            todo.Libelle = vm.Libelle;
            todo.State = vm.State;
            
            return todo;
        }
        public static void UpdateTodoFromVM(Todo todo, TodoAddVM vm)
        {
            todo.Libelle = vm.Libelle;
            todo.Description = vm.Description;
            todo.State = vm.State;
            todo.DateLimite = vm.DateLimite;
        }

    }
}
