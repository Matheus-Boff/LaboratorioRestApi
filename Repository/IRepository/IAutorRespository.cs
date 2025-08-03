namespace LaboratorioRestApi.Repository.IRepository
{
    public interface IAutorRepository
    {
        Task<Autor> AdicionarAsync(Autor autor);
        Task<Autor?> BuscarPorIdAsync(int id);
        Task<IEnumerable<Autor>> BuscarPorUltimoNomeAsync(string ultimoNome);
        Task<Autor?> AtualizarAsync(int id, Autor autor);
    }
}