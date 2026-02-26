using AlAsma.Web.Data;
using AlAsma.Web.Interfaces;
using AlAsma.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace AlAsma.Web.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly AppDbContext _db;

    public AuthorRepository(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Author>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _db.Authors
                    .Include(a => a.Sales)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _db.Authors
                    .Include(a => a.Sales)
                    .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<Author?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        => await _db.Authors.FirstOrDefaultAsync(a => a.Code == code, cancellationToken);

    /// <inheritdoc />
    public async Task<bool> CodeExistsAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default)
        => await _db.Authors
                    .AnyAsync(a => a.Code == code && (!excludeId.HasValue || a.Id != excludeId.Value), cancellationToken);
    public async Task AddAsync(Author author, CancellationToken cancellationToken = default) => await _db.Authors.AddAsync(author, cancellationToken);
    public void Update(Author author) => _db.Authors.Update(author);
    public void Delete(Author author)
    {
        author.IsDeleted = true;
        author.DeletedAt = DateTime.UtcNow;
        _db.Authors.Update(author);
    }
}
