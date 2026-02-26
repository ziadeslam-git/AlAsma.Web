using AlAsma.Web.Data;
using AlAsma.Web.Interfaces;

namespace AlAsma.Web.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;

    public UnitOfWork(AppDbContext db, IAuthorRepository authors, ISaleRepository sales)
    {
        _db = db;
        Authors = authors;
        Sales = sales;
    }

    public IAuthorRepository Authors { get; }
    public ISaleRepository Sales { get; }

    /// <summary>
    /// Saves changes to the database asynchronously with optional cancellation.
    /// </summary>
    public async Task<int> SaveAsync(CancellationToken cancellationToken = default) => await _db.SaveChangesAsync(cancellationToken);
    public void Dispose() => _db.Dispose();
}
