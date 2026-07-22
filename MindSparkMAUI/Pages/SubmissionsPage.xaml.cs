using Microsoft.EntityFrameworkCore;
using MindSpark.Shared.Data;

namespace MindSparkMAUI.Pages;

public partial class SubmissionsPage : ContentPage
{
    public SubmissionsPage()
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
        var submissions = await db.ContentSubmissions
            .Include(c => c.Author)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        SubmissionsCollection.ItemsSource = submissions;
    }

    private async void OnRefresh(object? sender, EventArgs e)
    {
        await LoadData();
        RefreshView.IsRefreshing = false;
    }
}
