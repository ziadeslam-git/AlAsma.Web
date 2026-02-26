using AlAsma.Web.DTOs;
using AlAsma.Web.Interfaces;
using AlAsma.Web.Models;

namespace AlAsma.Web.Services;

public class AuthorService(IUnitOfWork uow) : IAuthorService
{
    private readonly IUnitOfWork _uow = uow;

    public async Task<IEnumerable<AuthorViewModel>> GetAllAsync()
        => (await _uow.Authors.GetAllAsync()).Select(ToViewModel);

    public async Task<AuthorViewModel?> GetByIdAsync(int id)
    {
        var a = await _uow.Authors.GetByIdAsync(id);
        return a is null ? null : ToViewModel(a);
    }

    public async Task<(bool, string)> CreateAsync(AuthorCreateDto dto)
    {
        if (await _uow.Authors.CodeExistsAsync(dto.Code))
            return (false, $"الكود '{dto.Code}' مستخدم بالفعل");

        await _uow.Authors.AddAsync(new Author
        {
            Name = dto.Name,
            Code = dto.Code,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            ContractStart = dto.ContractStart,
            ContractEnd = dto.ContractEnd,
            BasicFees = dto.BasicFees,
            CreatedAt = DateTime.Now
        });

        await _uow.SaveAsync();
        return (true, "تم إضافة المؤلف بنجاح");
    }

    public async Task<(bool, string)> UpdateAsync(AuthorUpdateDto dto)
    {
        var author = await _uow.Authors.GetByIdAsync(dto.Id);
        if (author is null) return (false, "المؤلف غير موجود");

        if (author.Code != dto.Code && await _uow.Authors.CodeExistsAsync(dto.Code, dto.Id))
            return (false, $"الكود '{dto.Code}' مستخدم بالفعل");

        author.Name = dto.Name;
        author.Code = dto.Code;
        author.ContractStart = dto.ContractStart;
        author.ContractEnd = dto.ContractEnd;
        author.BasicFees = dto.BasicFees;
        author.UpdatedAt = DateTime.Now;

        if (!string.IsNullOrWhiteSpace(dto.NewPassword))
            author.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

        _uow.Authors.Update(author);
        await _uow.SaveAsync();
        return (true, "تم التعديل بنجاح");
    }

    public async Task<(bool, string)> DeleteAsync(int id)
    {
        var author = await _uow.Authors.GetByIdAsync(id);
        if (author is null) return (false, "المؤلف غير موجود");

        if (author.Sales.Count != 0)
            return (false, "لا يمكن حذف مؤلف لديه مبيعات مسجّلة");

        _uow.Authors.Delete(author);
        await _uow.SaveAsync();
        return (true, "تم الحذف بنجاح");
    }

    public async Task<IEnumerable<AuthorViewModel>> SearchAsync(string term, string by = "name")
    {
        var all = await _uow.Authors.GetAllAsync();
        var lower = term.ToLower();
        var res = by == "code"
            ? all.Where(a => a.Code.ToLower().Contains(lower))
            : all.Where(a => a.Name.ToLower().Contains(lower));

        return res.Select(ToViewModel);
    }

    // ─── Mapper ───────────────────────────────────────
    private static AuthorViewModel ToViewModel(Author a) => new()
    {
        Id = a.Id,
        Name = a.Name,
        Code = a.Code,
        BasicFees = a.BasicFees,
        ContractStart = a.ContractStart,
        ContractEnd = a.ContractEnd,
        ContractStatus = a.ContractStatus,
        DaysRemaining = a.DaysRemaining,
        AddedDate = a.CreatedAt.ToString("dd/MM/yyyy hh:mm tt"),
        SalesCount = a.Sales?.Count ?? 0
    };
}