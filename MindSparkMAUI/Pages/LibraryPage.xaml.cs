using Microsoft.EntityFrameworkCore;
using MindSpark.Shared.Data;

namespace MindSparkMAUI.Pages;

public partial class LibraryPage : ContentPage
{
    public LibraryPage()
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
        var items = await db.ContentLibrary
            .OrderBy(i => i.Category)
            .ThenBy(i => i.Title)
            .ToListAsync();

        LibraryLayout.Children.Clear();

        if (items.Count == 0)
        {
            LibraryLayout.Children.Add(new Label
            {
                Text = "Library is empty.",
                TextColor = Color.Parse("#64748b"),
                FontSize = 15,
                HorizontalTextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 40, 0, 0)
            });
            return;
        }

        var grouped = items.GroupBy(i => i.Category);
        foreach (var group in grouped)
        {
            LibraryLayout.Children.Add(new Label
            {
                Text = group.Key + "s",
                TextColor = Color.Parse("#38bdf8"),
                FontSize = 18,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(0, 12, 0, 4)
            });

            foreach (var item in group)
            {
                var card = new Frame
                {
                    BackgroundColor = Color.Parse("#1e293b"),
                    CornerRadius = 8,
                    Padding = 12,
                    HasShadow = false,
                    Margin = new Thickness(0, 2)
                };

                var cardContent = new VerticalStackLayout { Spacing = 2 };
                cardContent.Children.Add(new Label
                {
                    Text = item.Title,
                    TextColor = Color.Parse("#e2e8f0"),
                    FontSize = 14,
                    FontAttributes = FontAttributes.Bold
                });
                cardContent.Children.Add(new Label
                {
                    Text = item.Body,
                    TextColor = Color.Parse("#94a3b8"),
                    FontSize = 12
                });

                card.Content = cardContent;
                LibraryLayout.Children.Add(card);
            }
        }
    }

    private async void OnRefresh(object? sender, EventArgs e)
    {
        await LoadData();
        RefreshView.IsRefreshing = false;
    }
}
