using AlAsma.Web.DTOs;
using AlAsma.Web.Models;

namespace AlAsma.Web.Interfaces;

// ══════════════════════════════════════════════════════
//  REPOSITORIES
// ══════════════════════════════════════════════════════

public interface IUnitOfWork : IDisposable
{
    IAuthorRepository Authors { get; }
    ISaleRepository Sales { get; }
    /// <summary>
    /// Saves pending changes to the database.
    /// </summary>
    Task<int> SaveAsync(CancellationToken cancellationToken = default);
}

// ══════════════════════════════════════════════════════
//  SERVICES
// ══════════════════════════════════════════════════════

public interface IAuthorService
{
    Task<IEnumerable<AuthorViewModel>> GetAllAsync();
    Task<AuthorViewModel?> GetByIdAsync(int id);
    Task<(bool Success, string Message)> CreateAsync(AuthorCreateDto dto);
    Task<(bool Success, string Message)> UpdateAsync(AuthorUpdateDto dto);
    Task<(bool Success, string Message)> DeleteAsync(int id);
    Task<IEnumerable<AuthorViewModel>> SearchAsync(string term, string by = "name");
}

public interface ISaleService
{
    Task<IEnumerable<SaleViewModel>> GetAllAsync();
    Task<IEnumerable<SaleViewModel>> GetByAuthorIdAsync(int authorId);
    Task<SaleViewModel?> GetByIdAsync(int id);
    Task<(bool Success, string Message)> CreateAsync(SaleCreateDto dto);
    Task<(bool Success, string Message)> UpdateAsync(SaleUpdateDto dto);
    Task<(bool Success, string Message)> DeleteAsync(int id);
    Task<IEnumerable<SaleViewModel>> SearchAsync(string term, string by = "title");
    Task<byte[]> ExportToWordAsync(int? authorId = null);
}

public interface IAuthService
{
    Task<Author?> ValidateAsync(string code, string password);
}