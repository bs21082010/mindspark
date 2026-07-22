using Microsoft.EntityFrameworkCore;
using MindSpark.Shared.Models;

namespace MindSpark.Shared.Data;

public class AppDbContext : DbContext
{
    public AppDbContext() { }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Assembly> Assemblies => Set<Assembly>();
    public DbSet<AssemblySlot> AssemblySlots => Set<AssemblySlot>();
    public DbSet<ContentSubmission> ContentSubmissions => Set<ContentSubmission>();
    public DbSet<Badge> Badges => Set<Badge>();
    public DbSet<UserBadge> UserBadges => Set<UserBadge>();
    public DbSet<ContentLibraryItem> ContentLibrary => Set<ContentLibraryItem>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (!options.IsConfigured)
        {
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MindSpark", "mindspark.db");
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            options.UseSqlite($"Data Source={dbPath}");
        }
    }

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<User>().HasIndex(u => u.Username).IsUnique();
        m.Entity<User>().HasIndex(u => u.Email).IsUnique();
        m.Entity<AssemblySlot>().HasOne(s => s.Assembly).WithMany(a => a.Slots).HasForeignKey(s => s.AssemblyId);
        m.Entity<AssemblySlot>().HasOne(s => s.ClaimedBy).WithMany(u => u.ClaimedSlots).HasForeignKey(s => s.ClaimedById);
        m.Entity<AssemblySlot>().HasOne(s => s.Content).WithMany().HasForeignKey(s => s.ContentId);
        m.Entity<ContentSubmission>().HasOne(c => c.Author).WithMany(u => u.Submissions).HasForeignKey(c => c.AuthorId);
        m.Entity<UserBadge>().HasOne(ub => ub.User).WithMany().HasForeignKey(ub => ub.UserId);
        m.Entity<UserBadge>().HasOne(ub => ub.Badge).WithMany().HasForeignKey(ub => ub.BadgeId);
    }
}
