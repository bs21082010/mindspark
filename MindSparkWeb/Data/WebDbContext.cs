using Microsoft.EntityFrameworkCore;
using MindSpark.Shared.Data;

namespace MindSparkWeb.Data;

public class WebDbContext : AppDbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (!options.IsConfigured)
        {
            var dbPath = Path.Combine(AppContext.BaseDirectory, "mindspark.db");
            options.UseSqlite($"Data Source={dbPath}");
        }
    }
}
