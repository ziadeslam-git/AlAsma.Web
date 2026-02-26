namespace AlAsma.Web.Interfaces;

public interface IBaseRepository<T> where T : class
{
    /// <summary>
    /// Adds an entity to the underlying store asynchronously.
    /// </summary>
    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing entity in the underlying store.
    /// </summary>
    void Update(T entity);

    /// <summary>
    /// Marks an entity for deletion (implementation may perform a soft delete).
    /// </summary>
    void Delete(T entity);
}
