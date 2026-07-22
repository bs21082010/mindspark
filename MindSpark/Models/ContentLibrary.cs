namespace MindSpark.Models;

public enum LibraryCategory { Word, Idiom, Quote, Thought }

public class ContentLibraryItem
{
    public int Id { get; set; }
    public LibraryCategory Category { get; set; }
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public string? Source { get; set; }
    public int TimesUsed { get; set; }
}
