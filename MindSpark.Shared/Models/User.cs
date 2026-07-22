using System.Text.Json.Serialization;

namespace MindSpark.Shared.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UserRole { Student, Teacher, Admin }
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TeacherType { PGT, TGT }

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string FullName { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Student;
    public TeacherType? TeacherType { get; set; }
    public string? Grade { get; set; }
    public int Points { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ContentSubmission> Submissions { get; set; } = new List<ContentSubmission>();
    public ICollection<AssemblySlot> ClaimedSlots { get; set; } = new List<AssemblySlot>();
}
