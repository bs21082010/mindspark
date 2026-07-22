using System.Text.Json.Serialization;

namespace MindSpark.Shared.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SlotType
{
    WordOfDay, Idiom, Thought, Announcement,
    Prayer, Pledge, Advertisement, Custom
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SlotStatus
{
    Open, Claimed, Submitted, Approved, Rejected, AutoFilled
}

public class AssemblySlot
{
    public int Id { get; set; }
    public int AssemblyId { get; set; }
    public SlotType SlotType { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public int Order { get; set; }
    public int DurationMinutes { get; set; } = 3;
    public string? StartTime { get; set; }
    public string? EndTime { get; set; }
    public SlotStatus Status { get; set; } = SlotStatus.Open;
    public int? ClaimedById { get; set; }
    public int? ContentId { get; set; }
    public string? AutoFillContent { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Assembly Assembly { get; set; } = null!;
    public User? ClaimedBy { get; set; }
    public ContentSubmission? Content { get; set; }
}
