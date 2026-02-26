using AlAsma.Web.DTOs;
using AlAsma.Web.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlAsma.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class AuthorsController(IAuthorService authorService) : Controller
{
    private readonly IAuthorService _authorService = authorService;

    // GET: /Admin/Authors/Manage
    public async Task<IActionResult> Manage()
    {
        var authors = await _authorService.GetAllAsync();
        return View(authors);
    }

    // GET: /Admin/Authors/Search?term=xx&by=name
    [HttpGet]
    public async Task<IActionResult> Search(string term, string by = "name")
    {
        var results = string.IsNullOrWhiteSpace(term)
            ? await _authorService.GetAllAsync()
            : await _authorService.SearchAsync(term, by);

        return Json(results);
    }

    // POST: /Admin/Authors/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] AuthorCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var (success, message) = await _authorService.CreateAsync(dto);
        return success ? Ok(new { message }) : BadRequest(new { message });
    }

    // POST: /Admin/Authors/Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update([FromBody] AuthorUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var (success, message) = await _authorService.UpdateAsync(dto);
        return success ? Ok(new { message }) : BadRequest(new { message });
    }

    // POST: /Admin/Authors/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var (success, message) = await _authorService.DeleteAsync(id);
        return success ? Ok(new { message }) : BadRequest(new { message });
    }
}