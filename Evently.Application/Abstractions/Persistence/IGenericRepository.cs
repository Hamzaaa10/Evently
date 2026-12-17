
using Evently.Application.Common.Models;

namespace Evently.Application.Abstractions.Persistence;

public interface IGenericRepository<T> where T : class
{
    Task<PaginatedList<T>> GetPaginatedAsync(
    int pageNumber,
    int pageSize,
    CancellationToken cancellationToken = default);
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    void Update(T entity);

    void Delete(T entity);
}
