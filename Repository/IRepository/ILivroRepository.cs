namespace LaboratorioRestApi.Repository.IRepository
{
    public interface ILivroRepository
    {
        Task<Livro> AdicionarAsync(Livro livro);
        Task<IEnumerable<Livro>> BuscarTodosAsync();
        Task<Livro?> BuscarPorIdAsync(int id);
        Task<IEnumerable<Livro>> BuscarPorAutorAsync(int autorId);
    }
}