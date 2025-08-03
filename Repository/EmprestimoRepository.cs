using LaboratorioRestApi.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace LaboratorioRestApi.Repositories
{
    public class EmprestimoRepository : IEmprestimoRepository
    {
        private readonly LaboratorioContext _context;

        public EmprestimoRepository(LaboratorioContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Emprestimo>> BuscarTodosAsync()
        {
            return await _context.Emprestimos
                .Include(e => e.Livro)
                .ToListAsync();
        }

        public async Task<Emprestimo> NovoEmprestimoAsync(int livroId)
        {
            var emprestimo = new Emprestimo
            {
                LivroId = livroId,
                DataRetirada = DateTime.Now,
                DataDevolucao = DateTime.Now.AddDays(7), // 7 dias para devoluçao
                Entregue = false

            };

            return await AdicionarAsync(emprestimo);
        }


        public async Task<Emprestimo> AdicionarAsync(Emprestimo emprestimo)
        {
            var livro = await _context.Livros.FindAsync(emprestimo.LivroId);
            if (livro.Disponivel == false)
            {
                return null; // livro nao disponivle
            }
            _context.Emprestimos.Add(emprestimo);

            // se o livro estiver disponível, marca como não disponível
            if (livro != null)
            {
                livro.Disponivel = false;
                _context.Entry(livro).State = EntityState.Modified;
            }
            else
            {
                return null; // not found
            }

            livro.EmprestimoId = emprestimo.Id;

            await _context.SaveChangesAsync();
            return emprestimo;
        }

        public async Task<Emprestimo?> BuscarPorIdAsync(int id)
        {
            return await _context.Emprestimos
                .Include(e => e.Livro)
                .FirstOrDefaultAsync(e => e.Id == id);
        }


        public async Task<Emprestimo> AtualizarAsync(int id, Emprestimo emprestimo)
        {
            var emprestimoOriginal = await _context.Emprestimos.FindAsync(id);
            if (emprestimoOriginal == null) return null;

            emprestimoOriginal.DataRetirada = emprestimo.DataRetirada;
            emprestimoOriginal.DataDevolucao = emprestimo.DataDevolucao;
            emprestimoOriginal.LivroId = emprestimo.LivroId;
            emprestimoOriginal.Entregue = emprestimo.Entregue;

            _context.Entry(emprestimoOriginal).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return emprestimoOriginal;
        }

        public async Task<IEnumerable<Emprestimo>> BuscarAbertosPorLivroAsync(int livroId)
        {
            return await _context.Emprestimos
                .Where(e => e.LivroId == livroId && !e.Entregue)
                .Include(e => e.Livro)
                .ToListAsync();
        }
        
        public async Task<Emprestimo?> FecharEmprestimoAsync(int id)
        {
            var emprestimo = await _context.Emprestimos.FindAsync(id);
            if (emprestimo == null) return null;
            

            emprestimo.Entregue = true;
            emprestimo.DataDevolucao = DateTime.Now;

            // seta o livro como disponivel
            var livro = await _context.Livros.FindAsync(emprestimo.LivroId);
            if (livro != null)
            {
                livro.Disponivel = true;
                livro.EmprestimoId = null; // limpa o id do emprestimo
                _context.Entry(livro).State = EntityState.Modified;
            }

            _context.Entry(emprestimo).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return emprestimo;
        }
    }
}