using AlAsma.Web.Data;
using AlAsma.Web.Interfaces;
using AlAsma.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace AlAsma.Web.Repositories;

public class SaleRepository : ISaleRepository
{
    private readonly AppDbContext _db;

    public SaleRepository(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Sale>> GetAllWithAuthorAsync(CancellationToken cancellationToken = default)
        => await _db.Sales
                    .Include(s => s.Author)
                    .AsNoTracking()
                    .OrderByDescending(s => s.SaleDate)
                    .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<Sale>> GetByAuthorIdAsync(int authorId, CancellationToken cancellationToken = default)
        => await _db.Sales
                    .Include(s => s.Author)
                    .Where(s => s.AuthorId == authorId)
                    .AsNoTracking()
                    .OrderByDescending(s => s.SaleDate)
                    .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _db.Sales
                    .Include(s => s.Author)
                    .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<Sale>> SearchByTitleAsync(string term, CancellationToken cancellationToken = default)
        => await _db.Sales
                    .Include(s => s.Author)
                    .Where(s => s.BookTitle.StartsWith(term))
                    .AsNoTracking()
                    .OrderByDescending(s => s.SaleDate)
                    .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<Sale>> SearchByAuthorCodeAsync(string code, CancellationToken cancellationToken = default)
        => await _db.Sales
                    .Include(s => s.Author)
                    .Where(s => s.Author.Code.StartsWith(code))
                    .AsNoTracking()
                    .OrderByDescending(s => s.SaleDate)
                    .ToListAsync(cancellationToken);

    public async Task AddAsync(Sale sale, CancellationToken cancellationToken = default) => await _db.Sales.AddAsync(sale, cancellationToken);
    public void Update(Sale sale) => _db.Sales.Update(sale);
    public void Delete(Sale sale)
    {
        sale.IsDeleted = true;
        sale.DeletedAt = DateTime.UtcNow;
        _db.Sales.Update(sale);
    }
}
