using System.ComponentModel.DataAnnotations;

namespace LaboratorioRestApi
{
    public class Emprestimo
    {
        [Key]
        public int Id { get; set; }

        public int LivroId { get; set; }
        public Livro Livro { get; set; }

        [Required]
        public DateTime DataRetirada { get; set; }

        public DateTime? DataDevolucao { get; set; }

        public bool Entregue { get; set; }

        public decimal ValorMulta { get; set; }
    }
}