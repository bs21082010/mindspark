namespace MindSpark.Api.Models;

public record RegisterRequest(string Username, string Email, string Password, string FullName, string? Role, string? TeacherType, string? Grade);
public record LoginRequest(string Username, string Password);
public record AuthResponse(string Token, UserDto User);
public record UserDto(int Id, string Username, string Email, string FullName, string Role, string? TeacherType, string? Grade, int Points, DateTime CreatedAt);

public record AssemblyDto(int Id, string Title, DateOnly AssemblyDate, string StartTime, string? EndTime, string? Description, bool IsActive, DateTime CreatedAt, int SlotCount);
public record AssemblyDetailDto(int Id, string Title, DateOnly AssemblyDate, string StartTime, string? EndTime, string? Description, bool IsActive, DateTime CreatedAt, List<SlotDto> Slots);
public record SlotDto(int Id, int AssemblyId, string SlotType, string Title, string? Description, int Order, int DurationMinutes, string? StartTime, string? EndTime, string Status, int? ClaimedById, string? ClaimedByName, int? ContentId, string? AutoFillContent);

public record CreateAssemblyRequest(string Title, DateOnly AssemblyDate, string StartTime, string? EndTime, string? Description);
public record UpdateAssemblyRequest(string Title, DateOnly AssemblyDate, string StartTime, string? EndTime, string? Description, bool IsActive);
public record CreateSlotRequest(string SlotType, string Title, string? Description, int Order, int DurationMinutes, string? StartTime, string? EndTime);
public record UpdateSlotRequest(string? Title, string? Description, int? Order, int? DurationMinutes, string? StartTime, string? EndTime, string? Status);
public record ReorderSlotsRequest(List<SlotOrder> Slots);
public record SlotOrder(int Id, int Order);

public record SubmissionDto(int Id, string Title, string Body, string? Category, string SlotType, int AuthorId, string? AuthorName, string Status, DateTime CreatedAt);
public record CreateSubmissionRequest(string Title, string Body, string? Category, string SlotType);
public record ReviewSubmissionRequest(string Status);

public record BadgeDto(int Id, string Name, string Description, string Icon, int PointsRequired);
public record LibraryItemDto(int Id, string Category, string Title, string Body, string? Source);
