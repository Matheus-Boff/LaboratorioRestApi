using LaboratorioRestApi.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace LaboratorioRestApi.Repositories
{
    public class AutorRepository : IAutorRepository
    {
        private readonly LaboratorioContext _context;

        public AutorRepository(LaboratorioContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Autor>> BuscarPorUltimoNomeAsync(string ultimoNome)
        {
            return await _context.Autores
                .Where(a => a.UltimoNome.ToLower().Contains(ultimoNome.ToLower()))
                .ToListAsync();
        }

        public async Task<Autor> AdicionarAsync(Autor autor)
        {
            _context.Autores.Add(autor);
            await _context.SaveChangesAsync();
            return autor;
        }

        public async Task<Autor> AtualizarAsync(int id, Autor autor)
        {
            var autorOriginal = await _context.Autores.FindAsync(id);
            if (autorOriginal == null) return null;

            autorOriginal.PrimeiroNome = autor.PrimeiroNome;
            autorOriginal.UltimoNome = autor.UltimoNome;


            _context.Entry(autorOriginal).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return autorOriginal;
        }
        
        public async Task<Autor?> BuscarPorIdAsync(int id)
        {
            return await _context.Autores.FindAsync(id);
        }
    }
}