using Microsoft.EntityFrameworkCore;
using MindSpark.Shared.Data;

namespace MindSparkMAUI.Pages;

public partial class DashboardPage : ContentPage
{
    public DashboardPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadData();
    }

    private async Task LoadData()
    {
        using var db = new AppDbContext();

        var totalAssemblies = await db.Assemblies.CountAsync();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Role == UserRole.Admin)
                   ?? await db.Users.FirstOrDefaultAsync();

        TotalAssembliesLabel.Text = totalAssemblies.ToString();
        UserPointsLabel.Text = user?.Points.ToString() ?? "0";
        UserRoleLabel.Text = user?.Role.ToString() ?? "Student";

        var recentAssemblies = await db.Assemblies
            .OrderByDescending(a => a.AssemblyDate)
            .Take(10)
            .ToListAsync();

        RecentAssembliesCollection.ItemsSource = recentAssemblies;
    }

    private async void OnRefresh(object? sender, EventArgs e)
    {
        await LoadData();
        RefreshView.IsRefreshing = false;
    }
}
