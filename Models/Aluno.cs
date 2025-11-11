using System.ComponentModel.DataAnnotations;
using Microsoft.Build.Framework;
using RequiredAttribute = System.ComponentModel.DataAnnotations.RequiredAttribute;

namespace GestaoBiblioteca.Models
{
    public class Aluno
    {
        public int Id { get; set; }

        [Display(Name = "Nome do Aluno")]
        [Required(ErrorMessage = "O nome do aluno é obrigatório.")]
        public string Nome { get; set; }

        [Display(Name = "Matrícula")]
        [Required(ErrorMessage = "A Matrícula é obrigatória")]
        [RegularExpression(@"^\d+$", ErrorMessage = "O campo deve conter apenas números.")]
        public string Matricula { get; set; }
    }
}
