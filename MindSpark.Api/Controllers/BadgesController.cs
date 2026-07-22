using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindSpark.Api.Models;
using MindSpark.Shared.Data;

namespace MindSpark.Api.Controllers;

[ApiController]
[Route("api/badges")]
[Authorize]
public class BadgesController : ControllerBase
{
    private readonly AppDbContext _db;

    public BadgesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var badges = await _db.Badges
            .Select(b => new BadgeDto(b.Id, b.Name, b.Description, b.Icon, b.PointsRequired))
            .ToListAsync();
        return Ok(badges);
    }
}
