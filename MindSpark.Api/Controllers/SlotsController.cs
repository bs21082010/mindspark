using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindSpark.Api.Models;
using MindSpark.Shared.Data;
using MindSpark.Shared.Models;

namespace MindSpark.Api.Controllers;

[ApiController]
[Route("api/slots")]
[Authorize]
public class SlotsController : ControllerBase
{
    private readonly AppDbContext _db;

    public SlotsController(AppDbContext db) => _db = db;

    [HttpPut("{id}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Update(int id, UpdateSlotRequest req)
    {
        var s = await _db.AssemblySlots.FindAsync(id);
        if (s == null) return NotFound();

        if (req.Title != null) s.Title = req.Title;
        if (req.Description != null) s.Description = req.Description;
        if (req.Order.HasValue) s.Order = req.Order.Value;
        if (req.DurationMinutes.HasValue) s.DurationMinutes = req.DurationMinutes.Value;
        if (req.StartTime != null) s.StartTime = req.StartTime;
        if (req.EndTime != null) s.EndTime = req.EndTime;
        if (req.Status != null && Enum.TryParse<SlotStatus>(req.Status, out var st)) s.Status = st;

        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await _db.AssemblySlots.FindAsync(id);
        if (s == null) return NotFound();

        _db.AssemblySlots.Remove(s);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id}/claim")]
    public async Task<IActionResult> Claim(int id)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var s = await _db.AssemblySlots.Include(x => x.Assembly).FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) return NotFound();

        if (s.Status != SlotStatus.Open)
            return BadRequest("Slot is not available for claiming");

        s.ClaimedById = userId;
        s.Status = SlotStatus.Claimed;
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpPost("{id}/unclaim")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Unclaim(int id)
    {
        var s = await _db.AssemblySlots.FindAsync(id);
        if (s == null) return NotFound();

        s.ClaimedById = null;
        s.Status = SlotStatus.Open;
        s.ContentId = null;
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpPost("{id}/auto-fill")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> AutoFill(int id)
    {
        var s = await _db.AssemblySlots.FindAsync(id);
        if (s == null) return NotFound();

        var categoryMap = new Dictionary<SlotType, LibraryCategory?>
        {
            [SlotType.WordOfDay] = LibraryCategory.Word,
            [SlotType.Idiom] = LibraryCategory.Idiom,
            [SlotType.Thought] = LibraryCategory.Thought,
        };

        IQueryable<ContentLibraryItem> query = _db.ContentLibrary;
        if (categoryMap.TryGetValue(s.SlotType, out var cat) && cat.HasValue)
            query = query.Where(x => x.Category == cat.Value);

        var items = await query.ToListAsync();
        if (items.Count == 0)
            return BadRequest("No content available for auto-fill");

        var pick = items[Random.Shared.Next(items.Count)];
        s.AutoFillContent = $"{pick.Title} — {pick.Body}";
        s.Status = SlotStatus.AutoFilled;
        s.ClaimedById = null;
        pick.TimesUsed++;
        await _db.SaveChangesAsync();
        return Ok();
    }
}
