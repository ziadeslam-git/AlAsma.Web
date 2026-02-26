using AlAsma.Web.Models;

namespace AlAsma.Web.Interfaces;

public interface IAuthorRepository : IBaseRepository<Author>
{
    /// <summary>
    /// Returns all authors (excludes soft-deleted by default via EF query filters).
    /// </summary>
    Task<IEnumerable<Author>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds an author by identifier.
    /// </summary>
    Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds an author by code.
    /// </summary>
    Task<Author?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether a code exists excluding an optional author id.
    /// </summary>
    Task<bool> CodeExistsAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default);
}
