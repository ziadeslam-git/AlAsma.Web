using AlAsma.Web.DTOs;
using AlAsma.Web.Interfaces;
using AlAsma.Web.Models;
using System.Text;

namespace AlAsma.Web.Services;

public class SaleService(IUnitOfWork uow) : ISaleService
{
    private readonly IUnitOfWork _uow = uow;

    public async Task<IEnumerable<SaleViewModel>> GetAllAsync()
        => (await _uow.Sales.GetAllWithAuthorAsync()).Select(ToViewModel);

    public async Task<IEnumerable<SaleViewModel>> GetByAuthorIdAsync(int authorId)
        => (await _uow.Sales.GetByAuthorIdAsync(authorId)).Select(ToViewModel);

    public async Task<SaleViewModel?> GetByIdAsync(int id)
    {
        var s = await _uow.Sales.GetByIdAsync(id);
        return s is null ? null : ToViewModel(s);
    }

    public async Task<(bool, string)> CreateAsync(SaleCreateDto dto)
    {
        var author = await _uow.Authors.GetByCodeAsync(dto.AuthorCode);
        if (author is null) return (false, $"كود الكاتب '{dto.AuthorCode}' غير موجود في النظام");

        await _uow.Sales.AddAsync(new Sale
        {
            BookTitle = dto.BookTitle,
            AuthorId = author.Id,
            SalePrice = dto.SalePrice,
            BasicExpenses = dto.BasicExpenses,
            TotalAmount = (dto.SalePrice + dto.BasicExpenses) * dto.Quantity,
            Quantity = dto.Quantity,
            StoreLocation = dto.StoreLocation,
            SaleDate = DateTime.Now
        });

        await _uow.SaveAsync();
        return (true, "تم تسجيل عملية البيع بنجاح");
    }

    public async Task<(bool, string)> UpdateAsync(SaleUpdateDto dto)
    {
        var sale = await _uow.Sales.GetByIdAsync(dto.Id);
        if (sale is null) return (false, "عملية البيع غير موجودة");

        var author = await _uow.Authors.GetByCodeAsync(dto.AuthorCode);
        if (author is null) return (false, $"كود الكاتب '{dto.AuthorCode}' غير موجود");

        sale.BookTitle = dto.BookTitle;
        sale.AuthorId = author.Id;
        sale.SalePrice = dto.SalePrice;
        sale.BasicExpenses = dto.BasicExpenses;
        sale.TotalAmount = (dto.SalePrice + dto.BasicExpenses) * dto.Quantity;
        sale.Quantity = dto.Quantity;
        sale.StoreLocation = dto.StoreLocation;
        sale.UpdatedAt = DateTime.Now;

        _uow.Sales.Update(sale);
        await _uow.SaveAsync();
        return (true, "تم التعديل بنجاح");
    }

    public async Task<(bool, string)> DeleteAsync(int id)
    {
        var sale = await _uow.Sales.GetByIdAsync(id);
        if (sale is null) return (false, "عملية البيع غير موجودة");

        _uow.Sales.Delete(sale);
        await _uow.SaveAsync();
        return (true, "تم الحذف بنجاح");
    }

    public async Task<IEnumerable<SaleViewModel>> SearchAsync(string term, string by = "title")
    {
        var results = by == "code"
            ? await _uow.Sales.SearchByAuthorCodeAsync(term)
            : await _uow.Sales.SearchByTitleAsync(term);

        return results.Select(ToViewModel);
    }

    public async Task<byte[]> ExportToWordAsync(int? authorId = null)
    {
        var sales = authorId.HasValue
            ? await _uow.Sales.GetByAuthorIdAsync(authorId.Value)
            : await _uow.Sales.GetAllWithAuthorAsync();

        var sb = new StringBuilder();
        sb.Append("<html dir='rtl'><head><meta charset='UTF-8'><style>");
        sb.Append("body{font-family:Arial;direction:rtl;}");
        sb.Append("table{border-collapse:collapse;width:100%;}");
        sb.Append("th,td{border:1px solid #333;padding:8px;text-align:center;}");
        sb.Append("th{background:#004643;color:white;}");
        sb.Append("</style></head><body>");
        sb.Append($"<h2 style='text-align:center;color:#004643;'>الأسمى للنشر والتوزيع — تقرير المبيعات</h2>");
        sb.Append($"<p style='text-align:center;'>تاريخ التقرير: {DateTime.Now:dd/MM/yyyy}</p>");
        sb.Append("<table><thead><tr><th>الكتاب</th><th>الكاتب</th><th>الكود</th><th>السعر</th><th>المصروفات</th><th>المجموع</th><th>الكمية</th><th>المنفذ</th><th>التاريخ</th></tr></thead><tbody>");

        foreach (var s in sales)
            sb.Append($"<tr><td>{s.BookTitle}</td><td>{s.Author.Name}</td><td>{s.Author.Code}</td><td>{s.SalePrice:N2}</td><td>{s.BasicExpenses:N2}</td><td>{s.TotalAmount:N2}</td><td>{s.Quantity}</td><td>{s.StoreLocation}</td><td>{s.SaleDate:dd/MM/yyyy hh:mm}</td></tr>");

        sb.Append("</tbody></table></body></html>");
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    // ─── Mapper ───────────────────────────────────────
    private static SaleViewModel ToViewModel(Sale s) => new()
    {
        Id = s.Id,
        BookTitle = s.BookTitle,
        AuthorName = s.Author?.Name ?? "",
        AuthorCode = s.Author?.Code ?? "",
        SalePrice = s.SalePrice,
        BasicExpenses = s.BasicExpenses,
        TotalAmount = s.TotalAmount,
        Quantity = s.Quantity,
        StoreLocation = s.StoreLocation,
        SaleDate = s.SaleDate.ToString("dd/MM/yyyy hh:mm tt")
    };
}