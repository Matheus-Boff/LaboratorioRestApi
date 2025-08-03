using System;
using System.ComponentModel.DataAnnotations;

namespace LaboratorioRestApi
{
    public class Livro
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Titulo { get; set; }

        public Autor Autor { get; set; }
        public int AutorId { get; set; }

        public bool Disponivel { get; set; }
        public int? EmprestimoId { get; set; }

        public ICollection<Emprestimo> Emprestimos { get; set; }
    }
}