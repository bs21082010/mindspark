using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindSpark.Api.Models;
using MindSpark.Shared.Data;

namespace MindSpark.Api.Controllers;

[ApiController]
[Route("api/library")]
[Authorize]
public class LibraryController : ControllerBase
{
    private readonly AppDbContext _db;

    public LibraryController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _db.ContentLibrary
            .Select(x => new LibraryItemDto(x.Id, x.Category.ToString(), x.Title, x.Body, x.Source))
            .ToListAsync();
        return Ok(items);
    }
}
