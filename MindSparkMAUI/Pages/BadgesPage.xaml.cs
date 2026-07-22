using Microsoft.EntityFrameworkCore;
using MindSpark.Shared.Data;

namespace MindSparkMAUI.Pages;

public partial class BadgesPage : ContentPage
{
    public BadgesPage()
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
        var badges = await db.Badges
            .OrderBy(b => b.PointsRequired)
            .ToListAsync();

        BadgesCollection.ItemsSource = badges;
    }

    private async void OnRefresh(object? sender, EventArgs e)
    {
        await LoadData();
        RefreshView.IsRefreshing = false;
    }
}
