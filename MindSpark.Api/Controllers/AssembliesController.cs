using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindSpark.Api.Models;
using MindSpark.Shared.Data;
using MindSpark.Shared.Models;

namespace MindSpark.Api.Controllers;

[ApiController]
[Route("api/assemblies")]
[Authorize]
public class AssembliesController : ControllerBase
{
    private readonly AppDbContext _db;

    public AssembliesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var assemblies = await _db.Assemblies
            .Select(a => new AssemblyDto(
                a.Id, a.Title, a.AssemblyDate, a.StartTime, a.EndTime,
                a.Description, a.IsActive, a.CreatedAt, a.Slots.Count))
            .ToListAsync();
        return Ok(assemblies);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var a = await _db.Assemblies
            .Include(x => x.Slots).ThenInclude(x => x.ClaimedBy)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (a == null) return NotFound();

        return Ok(new AssemblyDetailDto(
            a.Id, a.Title, a.AssemblyDate, a.StartTime, a.EndTime,
            a.Description, a.IsActive, a.CreatedAt,
            a.Slots.OrderBy(s => s.Order).Select(s => MapSlot(s)).ToList()));
    }

    [HttpPost]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Create(CreateAssemblyRequest req)
    {
        var a = new Assembly
        {
            Title = req.Title,
            AssemblyDate = req.AssemblyDate,
            StartTime = req.StartTime,
            EndTime = req.EndTime,
            Description = req.Description
        };
        _db.Assemblies.Add(a);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = a.Id },
            new AssemblyDto(a.Id, a.Title, a.AssemblyDate, a.StartTime, a.EndTime,
                a.Description, a.IsActive, a.CreatedAt, 0));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Update(int id, UpdateAssemblyRequest req)
    {
        var a = await _db.Assemblies.FindAsync(id);
        if (a == null) return NotFound();

        a.Title = req.Title;
        a.AssemblyDate = req.AssemblyDate;
        a.StartTime = req.StartTime;
        a.EndTime = req.EndTime;
        a.Description = req.Description;
        a.IsActive = req.IsActive;
        await _db.SaveChangesAsync();

        return Ok(new AssemblyDto(a.Id, a.Title, a.AssemblyDate, a.StartTime, a.EndTime,
            a.Description, a.IsActive, a.CreatedAt, a.Slots.Count));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var a = await _db.Assemblies.Include(x => x.Slots).FirstOrDefaultAsync(x => x.Id == id);
        if (a == null) return NotFound();

        _db.AssemblySlots.RemoveRange(a.Slots);
        _db.Assemblies.Remove(a);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id}/slots")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> AddSlot(int id, CreateSlotRequest req)
    {
        if (!await _db.Assemblies.AnyAsync(a => a.Id == id))
            return NotFound("Assembly not found");

        if (!Enum.TryParse<SlotType>(req.SlotType, out var slotType))
            return BadRequest("Invalid slot type");

        var slot = new AssemblySlot
        {
            AssemblyId = id,
            SlotType = slotType,
            Title = req.Title,
            Description = req.Description,
            Order = req.Order,
            DurationMinutes = req.DurationMinutes,
            StartTime = req.StartTime,
            EndTime = req.EndTime
        };
        _db.AssemblySlots.Add(slot);
        await _db.SaveChangesAsync();

        return Created($"api/slots/{slot.Id}", MapSlot(slot));
    }

    [HttpPut("{id}/slots/reorder")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> ReorderSlots(int id, ReorderSlotsRequest req)
    {
        var slots = await _db.AssemblySlots.Where(s => s.AssemblyId == id).ToListAsync();
        if (slots.Count == 0) return NotFound();

        foreach (var so in req.Slots)
        {
            var slot = slots.FirstOrDefault(s => s.Id == so.Id);
            if (slot != null) slot.Order = so.Order;
        }
        await _db.SaveChangesAsync();
        return Ok();
    }

    private static SlotDto MapSlot(AssemblySlot s) => new(
        s.Id, s.AssemblyId, s.SlotType.ToString(), s.Title, s.Description,
        s.Order, s.DurationMinutes, s.StartTime, s.EndTime,
        s.Status.ToString(), s.ClaimedById, s.ClaimedBy?.FullName,
        s.ContentId, s.AutoFillContent);
}
