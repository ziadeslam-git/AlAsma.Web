using AlAsma.Web.Models;

namespace AlAsma.Web.Interfaces;

public interface ISaleRepository : IBaseRepository<Sale>
{
    /// <summary>
    /// Get all sales including author navigation.
    /// </summary>
    Task<IEnumerable<Sale>> GetAllWithAuthorAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get sales for a specific author.
    /// </summary>
    Task<IEnumerable<Sale>> GetByAuthorIdAsync(int authorId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Find sale by id.
    /// </summary>
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Search sales by book title.
    /// </summary>
    Task<IEnumerable<Sale>> SearchByTitleAsync(string term, CancellationToken cancellationToken = default);

    /// <summary>
    /// Search sales by author code.
    /// </summary>
    Task<IEnumerable<Sale>> SearchByAuthorCodeAsync(string code, CancellationToken cancellationToken = default);
}
