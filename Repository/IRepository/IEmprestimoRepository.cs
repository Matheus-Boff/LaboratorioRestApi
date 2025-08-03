namespace LaboratorioRestApi.Repository.IRepository
{
    public interface IEmprestimoRepository
    {
        Task<Emprestimo> NovoEmprestimoAsync(int livroId);
        Task<Emprestimo> AdicionarAsync(Emprestimo emprestimo);
        Task<Emprestimo?> BuscarPorIdAsync(int id);
        Task<Emprestimo?> AtualizarAsync(int id, Emprestimo emprestimo);
        Task<IEnumerable<Emprestimo>> BuscarAbertosPorLivroAsync(int livroId);
        Task<Emprestimo?> FecharEmprestimoAsync(int id);
        Task<IEnumerable<Emprestimo>> BuscarTodosAsync();
    }
}