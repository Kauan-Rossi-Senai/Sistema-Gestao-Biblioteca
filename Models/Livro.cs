using System.ComponentModel.DataAnnotations;

namespace GestaoBiblioteca.Models
{
    public class Livro
    {
        public int Id { get; set; }

        [Display(Name = "Título")]
        [Required(ErrorMessage = "O título do livro é obrigatório.")]
        public string Titulo { get; set; }

        [Display(Name = "Autor")]
        [Required(ErrorMessage = "O autor do livro é obrigatório.")]
        public string Autor { get; set; }

        [Display(Name = "Ano de Publicação")]
        [Required(ErrorMessage = "O ano de publicação é obrigatório.")]
        [Range(0, 2025, ErrorMessage = "O ano de publicação deve ser válido.")]
        public int AnoPublicacao { get; set; }

        [Display(Name = "Estoque")]
        [Required(ErrorMessage = "A quantidade em estoque é obrigatória.")]
        [Range(0, int.MaxValue, ErrorMessage = "A quantidade em estoque não pode ser negativa.")]
        public int Estoque { get; set; }
        [Display(Name = "Categoria")]
        [Range(1, int.MaxValue, ErrorMessage = "A categoria é obrigatória.")]
        public int CategoriaId { get; set; }
        [Display(Name = "Categoria")]
        public Categoria? Categoria { get; set; }
    }
}
