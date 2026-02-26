using AlAsma.Web.DTOs;
using AlAsma.Web.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlAsma.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController(ISaleService saleService) : Controller
{
    private readonly ISaleService _saleService = saleService;

    // GET: /Admin/Dashboard/Index
    public async Task<IActionResult> Index()
    {
        var sales = await _saleService.GetAllAsync();
        return View(sales);
    }

    // GET: /Admin/Dashboard/Search?term=xx&by=title
    [HttpGet]
    public async Task<IActionResult> Search(string term, string by = "title")
    {
        var results = string.IsNullOrWhiteSpace(term)
            ? await _saleService.GetAllAsync()
            : await _saleService.SearchAsync(term, by);

        return Json(results);
    }

    // GET: /Admin/Dashboard/ExportWord
    public async Task<IActionResult> ExportWord()
    {
        var file = await _saleService.ExportToWordAsync();
        return File(file, "application/msword", $"AlAsma_Sales_{DateTime.Now:yyyyMMdd}.doc");
    }

    // POST: /Admin/Dashboard/CreateSale
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSale([FromBody] SaleCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var (success, message) = await _saleService.CreateAsync(dto);
        return success ? Ok(new { message }) : BadRequest(new { message });
    }

    // POST: /Admin/Dashboard/UpdateSale
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSale([FromBody] SaleUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var (success, message) = await _saleService.UpdateAsync(dto);
        return success ? Ok(new { message }) : BadRequest(new { message });
    }

    // POST: /Admin/Dashboard/DeleteSale/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSale(int id)
    {
        var (success, message) = await _saleService.DeleteAsync(id);
        return success ? Ok(new { message }) : BadRequest(new { message });
    }
}