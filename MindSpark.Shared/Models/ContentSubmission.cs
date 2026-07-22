using System.Text.Json.Serialization;

namespace MindSpark.Shared.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ContentStatus { Pending, Approved, Rejected }

public class ContentSubmission
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public string? Category { get; set; }
    public SlotType SlotType { get; set; }
    public int AuthorId { get; set; }
    public ContentStatus Status { get; set; } = ContentStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User Author { get; set; } = null!;
}
