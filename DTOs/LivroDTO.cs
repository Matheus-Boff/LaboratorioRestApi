using System;
using System.ComponentModel.DataAnnotations;

namespace LaboratorioRestApi
{
    public class LivroDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string NomeAutor { get; set; }
        public int AutorId { get; set; }
        public bool Disponivel { get; set; }
        public int EmprestimoId { get; set; }
    }
}