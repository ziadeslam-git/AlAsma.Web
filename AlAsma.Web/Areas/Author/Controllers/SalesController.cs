using AlAsma.Web.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AlAsma.Web.Areas.Author.Controllers;

[Area("Author")]
[Authorize(Roles = "Author")]
public class SalesController(ISaleService saleService) : Controller
{
    private readonly ISaleService _saleService = saleService;

    // GET: /Author/Sales/MySales
    public async Task<IActionResult> MySales()
    {
        // ✅ AuthorId من الـ Cookie فقط — لا يُقبل من الـ URL
        var authorIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(authorIdClaim, out int authorId))
            return Unauthorized();

        var sales = await _saleService.GetByAuthorIdAsync(authorId);
        ViewBag.AuthorName = User.FindFirstValue(ClaimTypes.Name);
        return View(sales);
    }

    // GET: /Author/Sales/Export
    public async Task<IActionResult> Export()
    {
        var authorIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(authorIdClaim, out int authorId))
            return Unauthorized();

        var file = await _saleService.ExportToWordAsync(authorId);
        return File(file, "application/msword", $"MySales_{DateTime.Now:yyyyMMdd}.doc");
    }
}