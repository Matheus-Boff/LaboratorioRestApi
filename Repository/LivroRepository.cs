using Microsoft.EntityFrameworkCore;

namespace LaboratorioRestApi.Repositories
{
    public class LivroRepository
    {
        private readonly LaboratorioContext _context;

        public LivroRepository(LaboratorioContext context)
        {
            _context = context;
        }

        public async Task<Livro> AdicionarAsync(Livro livro)
        {
            _context.Livros.Add(livro);
            await _context.SaveChangesAsync();
            return livro;
        }

        public async Task<IEnumerable<Livro>> BuscarTodosAsync()
        {
            return await _context.Livros.Include(l => l.Autor).ToListAsync();
        }
        
        public async Task<Livro?> BuscarPorIdAsync(int id)
        {
            return await _context.Livros
                .Include(l => l.Autor)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<IEnumerable<Livro>> BuscarPorAutorAsync(int autorId)
        {
            return await _context.Livros
                .Where(l => l.AutorId == autorId)
                .Include(l => l.Autor)
                .ToListAsync();
        }
    }
}