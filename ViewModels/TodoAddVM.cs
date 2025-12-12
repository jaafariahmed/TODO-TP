using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using TpTodo.Enums;

namespace TpTodo.ViewModels
{
    public class TodoAddVM
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Libelle { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }
        public State State { get; set; }
    }
}
