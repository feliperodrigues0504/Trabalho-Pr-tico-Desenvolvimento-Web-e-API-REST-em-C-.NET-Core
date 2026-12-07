namespace OficinaMecanica.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task AdicionarAsync(T entidade);
    void Atualizar(T entidade);
    Task<T?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<T>> ObterTodosAsync();
    void Remover(T entidade);
}
