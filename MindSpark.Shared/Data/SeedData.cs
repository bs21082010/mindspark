using MindSpark.Shared.Models;

namespace MindSpark.Shared.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext db)
    {
        db.Database.EnsureCreated();
        if (db.Users.Any()) return;

        db.Users.Add(new User
        {
            Username = "admin", Email = "admin@school.edu",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            FullName = "Administrator", Role = UserRole.Admin
        });
        db.Users.Add(new User
        {
            Username = "SSAP", Email = "ssap@school.edu",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("SSAP"),
            FullName = "SSAP Teacher", Role = UserRole.Teacher, TeacherType = TeacherType.PGT
        });

        db.Badges.AddRange(
            new Badge { Name = "First Submission", Description = "Submit your first content", Icon = "star", PointsRequired = 0 },
            new Badge { Name = "10 Submissions", Description = "Submit 10 pieces of content", Icon = "trophy", PointsRequired = 50 },
            new Badge { Name = "50 Points", Description = "Earn 50 points", Icon = "medal", PointsRequired = 50 },
            new Badge { Name = "100 Points", Description = "Earn 100 points", Icon = "crown", PointsRequired = 100 },
            new Badge { Name = "Assembly Master", Description = "Claim 5 slots", Icon = "gem", PointsRequired = 25 },
            new Badge { Name = "Content King", Description = "Get 5 submissions approved", Icon = "fire", PointsRequired = 75 },
            new Badge { Name = "Perfect Week", Description = "Submit every day for a week", Icon = "sparkles", PointsRequired = 100 }
        );

        var idioms = new[] {
            ("Break the ice", "To initiate conversation in a social setting"),
            ("Hit the nail on the head", "To be exactly right"),
            ("Bite the bullet", "To endure something difficult"),
            ("Piece of cake", "Something very easy"),
            ("Let the cat out of the bag", "To reveal a secret"),
            ("On the ball", "Being quick and efficient"),
            ("Under the weather", "Feeling ill"),
            ("Cost an arm and a leg", "Very expensive"),
            ("Burning the midnight oil", "Working late at night"),
            ("A blessing in disguise", "Something good that seems bad at first")
        };
        foreach (var (t, b) in idioms)
            db.ContentLibrary.Add(new ContentLibraryItem { Category = LibraryCategory.Idiom, Title = t, Body = b });

        var words = new[] {
            ("Ephemeral", "Lasting for a very short time"),
            ("Eloquent", "Fluent and persuasive in speech"),
            ("Resilient", "Able to recover quickly"),
            ("Benevolent", "Well-meaning and kindly"),
            ("Pragmatic", "Dealing with things realistically"),
            ("Ambiguous", "Open to multiple interpretations"),
            ("Tenacious", "Holding firmly to something"),
            ("Versatile", "Able to adapt to many functions"),
            ("Visionary", "Thinking about the future"),
            ("Zenith", "The highest point")
        };
        foreach (var (t, b) in words)
            db.ContentLibrary.Add(new ContentLibraryItem { Category = LibraryCategory.Word, Title = t, Body = b });

        var quotes = new[] {
            ("Be the change you wish to see in the world", "Mahatma Gandhi"),
            ("The only limit is your imagination", "Unknown"),
            ("Success is not final, failure is not fatal", "Winston Churchill"),
            ("In the middle of difficulty lies opportunity", "Albert Einstein"),
            ("The best time to plant a tree was 20 years ago", "Chinese Proverb")
        };
        foreach (var (t, b) in quotes)
            db.ContentLibrary.Add(new ContentLibraryItem { Category = LibraryCategory.Quote, Title = t, Body = b });

        db.SaveChanges();
    }
}
