using System.ComponentModel.DataAnnotations;

namespace LaboratorioRestApi
{
    public class Autor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string PrimeiroNome { get; set; }

        [Required]
        [MaxLength(100)]
        public string UltimoNome { get; set; }

        public ICollection<Livro> Livros { get; set; }

    }
}