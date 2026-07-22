namespace MindSpark.Shared.Models;

public class Assembly
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateOnly AssemblyDate { get; set; }
    public string StartTime { get; set; } = "";
    public string? EndTime { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<AssemblySlot> Slots { get; set; } = new List<AssemblySlot>();
}
