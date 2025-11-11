using System.ComponentModel.DataAnnotations;

namespace GestaoBiblioteca.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Display(Name = "Categoria")]
        [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
        public string Nome { get; set; }
    }
}
