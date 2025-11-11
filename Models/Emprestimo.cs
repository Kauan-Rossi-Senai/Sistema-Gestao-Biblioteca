using System.ComponentModel.DataAnnotations;

namespace GestaoBiblioteca.Models
{
    public class Emprestimo
    {
        public int Id { get; set; }

        [Display(Name = "Livro")]
        [Range(1, int.MaxValue, ErrorMessage = "O livro é obrigatório.")]
        public int LivroId { get; set; }
        [Display(Name = "Livro")]
        public Livro? Livro { get; set; }
        [Display(Name = "Aluno")]
        [Range(1, int.MaxValue, ErrorMessage = "O aluno é obrigatório.")]
        public int AlunoId { get; set; }
        [Display(Name = "Aluno")]
        public Aluno? Aluno { get; set; }

        [Display(Name = "Data de Empréstimo")]
        [Required(ErrorMessage = "A data de empréstimo é obrigatória.")]
        [DataType(DataType.DateTime)]
        public DateTime DataEmprestimo { get; set; }

        [Display(Name = "Data de Devolução")]
        [DataType(DataType.DateTime)]
        public DateTime? DataDevolucao { get; set; }
    }
}
