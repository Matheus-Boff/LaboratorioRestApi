using System.ComponentModel.DataAnnotations;

namespace LaboratorioRestApi
{
    public class EmprestimoDTO
    {
        public int Id { get; set; }

        public int LivroId { get; set; }
        public string NomeLivro { get; set; }

        public DateTime DataRetirada { get; set; }

        public DateTime? DataDevolucao { get; set; }

        public bool Entregue { get; set; }

        public decimal ValorMulta { get; set; }
    }
}