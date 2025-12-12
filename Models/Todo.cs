using TpTodo.Enums;
namespace TpTodo.Models
{
    public class Todo
    {
        public int Id { get; set; }
        public string Libelle { get; set; }

        public string Description { get; set; }
     
        public DateTime DateLimite { get; set; }
        public State State { get; set; }
    }
}
