using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindSpark.Api.Models;
using MindSpark.Shared.Data;
using MindSpark.Shared.Models;

namespace MindSpark.Api.Controllers;

[ApiController]
[Route("api/submissions")]
[Authorize]
public class SubmissionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public SubmissionsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var submissions = await _db.ContentSubmissions
            .Include(s => s.Author)
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new SubmissionDto(
                s.Id, s.Title, s.Body, s.Category, s.SlotType.ToString(),
                s.AuthorId, s.Author.FullName, s.Status.ToString(), s.CreatedAt))
            .ToListAsync();
        return Ok(submissions);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSubmissionRequest req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (!Enum.TryParse<SlotType>(req.SlotType, out var slotType))
            return BadRequest("Invalid slot type");

        var submission = new ContentSubmission
        {
            Title = req.Title,
            Body = req.Body,
            Category = req.Category,
            SlotType = slotType,
            AuthorId = userId
        };
        _db.ContentSubmissions.Add(submission);
        await _db.SaveChangesAsync();

        var author = await _db.Users.FindAsync(userId);
        return Ok(new SubmissionDto(
            submission.Id, submission.Title, submission.Body, submission.Category,
            submission.SlotType.ToString(), userId, author!.FullName,
            submission.Status.ToString(), submission.CreatedAt));
    }

    [HttpPut("{id}/review")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Review(int id, ReviewSubmissionRequest req)
    {
        var sub = await _db.ContentSubmissions.Include(s => s.Author).FirstOrDefaultAsync(s => s.Id == id);
        if (sub == null) return NotFound();

        if (!Enum.TryParse<ContentStatus>(req.Status, out var status))
            return BadRequest("Invalid status (Pending/Approved/Rejected)");

        sub.Status = status;
        if (status == ContentStatus.Approved)
            sub.Author.Points += 10;

        await _db.SaveChangesAsync();
        return Ok(new SubmissionDto(
            sub.Id, sub.Title, sub.Body, sub.Category, sub.SlotType.ToString(),
            sub.AuthorId, sub.Author.FullName, sub.Status.ToString(), sub.CreatedAt));
    }
}
