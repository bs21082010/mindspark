using Microsoft.EntityFrameworkCore;
using MindSpark.Shared.Data;

namespace MindSparkMAUI.Pages;

public partial class TimelinePage : ContentPage
{
    private bool _canManage;

    public TimelinePage()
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

        var user = await db.Users.FirstOrDefaultAsync(u => u.Role == UserRole.Admin)
                   ?? await db.Users.FirstOrDefaultAsync();
        _canManage = user is { Role: UserRole.Teacher or UserRole.Admin };
        NewAssemblyButton.IsVisible = _canManage;

        var assemblies = await db.Assemblies
            .Include(a => a.Slots.OrderBy(s => s.Order))
            .OrderByDescending(a => a.AssemblyDate)
            .ToListAsync();

        AssembliesLayout.Children.Clear();

        if (assemblies.Count == 0)
        {
            AssembliesLayout.Children.Add(new Label
            {
                Text = "No assemblies yet.",
                TextColor = Color.Parse("#64748b"),
                FontSize = 15,
                HorizontalTextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 40, 0, 0)
            });
            return;
        }

        foreach (var assembly in assemblies)
        {
            AssembliesLayout.Children.Add(BuildAssemblyCard(assembly));
        }
    }

    private Frame BuildAssemblyCard(Assembly assembly)
    {
        var content = new VerticalStackLayout { Spacing = 4 };

        content.Children.Add(new Label
        {
            Text = assembly.Title,
            TextColor = Color.Parse("#e2e8f0"),
            FontSize = 17,
            FontAttributes = FontAttributes.Bold
        });

        var timeStr = $"{assembly.AssemblyDate:MMMM dd, yyyy} \u2022 {assembly.StartTime}";
        if (!string.IsNullOrEmpty(assembly.EndTime))
            timeStr += $" - {assembly.EndTime}";

        content.Children.Add(new Label
        {
            Text = timeStr,
            TextColor = Color.Parse("#94a3b8"),
            FontSize = 12
        });

        if (!string.IsNullOrEmpty(assembly.Description))
        {
            content.Children.Add(new Label
            {
                Text = assembly.Description,
                TextColor = Color.Parse("#94a3b8"),
                FontSize = 12
            });
        }

        if (_canManage)
        {
            var btnRow = new HorizontalStackLayout { Spacing = 8, Margin = new Thickness(0, 6, 0, 0) };

            var endTimeBtn = MakeSmallButton(
                string.IsNullOrEmpty(assembly.EndTime) ? "Set End Time" : $"End: {assembly.EndTime}");
            endTimeBtn.Clicked += async (_, _) => await OnSetEndTime(assembly);
            btnRow.Children.Add(endTimeBtn);

            var editBtn = MakeSmallButton("Edit");
            editBtn.Clicked += async (_, _) => await OnEditAssembly(assembly);
            btnRow.Children.Add(editBtn);

            var deleteBtn = MakeSmallButton("Delete");
            deleteBtn.Clicked += async (_, _) => await OnDeleteAssembly(assembly);
            btnRow.Children.Add(deleteBtn);

            content.Children.Add(btnRow);
        }

        if (assembly.Slots.Count > 0)
        {
            content.Children.Add(new Label
            {
                Text = $"Slots ({assembly.Slots.Count})",
                TextColor = Color.Parse("#e2e8f0"),
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(0, 8, 0, 0)
            });

            foreach (var slot in assembly.Slots)
            {
                content.Children.Add(BuildSlotView(slot));
            }
        }

        if (_canManage)
        {
            var addSlotBtn = new Button
            {
                Text = "+ Add Slot",
                BackgroundColor = Color.Parse("#0f172a"),
                TextColor = Color.Parse("#38bdf8"),
                FontSize = 13,
                CornerRadius = 6,
                HeightRequest = 34,
                Margin = new Thickness(0, 6, 0, 0)
            };
            var capturedAssembly = assembly;
            addSlotBtn.Clicked += async (_, _) => await OnAddSlot(capturedAssembly);
            content.Children.Add(addSlotBtn);
        }

        return new Frame
        {
            BackgroundColor = Color.Parse("#1e293b"),
            CornerRadius = 12,
            Padding = 16,
            HasShadow = false,
            Margin = new Thickness(0, 4),
            Content = content
        };
    }

    private View BuildSlotView(AssemblySlot slot)
    {
        var layout = new VerticalStackLayout { Spacing = 3, Padding = new Thickness(0, 6, 0, 6) };

        var topRow = new HorizontalStackLayout { Spacing = 8 };

        var badge = new Frame
        {
            BackgroundColor = GetSlotTypeColor(slot.SlotType),
            CornerRadius = 4,
            Padding = new Thickness(6, 2),
            HasShadow = false,
            VerticalOptions = LayoutOptions.Center,
            Content = new Label
            {
                Text = GetShortType(slot.SlotType),
                TextColor = Colors.White,
                FontSize = 10
            }
        };
        topRow.Children.Add(badge);

        topRow.Children.Add(new Label
        {
            Text = slot.Title,
            TextColor = Color.Parse("#e2e8f0"),
            FontSize = 14,
            FontAttributes = FontAttributes.Bold,
            VerticalOptions = LayoutOptions.Center,
            LineBreakMode = LineBreakMode.TailTruncation
        });

        topRow.Children.Add(new Label
        {
            Text = slot.Status.ToString(),
            TextColor = GetStatusColor(slot.Status),
            FontSize = 11,
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.EndAndExpand
        });

        layout.Children.Add(topRow);

        var timeInfo = !string.IsNullOrEmpty(slot.StartTime)
            ? $"{slot.StartTime}{(string.IsNullOrEmpty(slot.EndTime) ? "" : $" - {slot.EndTime}")} ({slot.DurationMinutes} min)"
            : $"{slot.DurationMinutes} min";
        layout.Children.Add(new Label { Text = timeInfo, TextColor = Color.Parse("#64748b"), FontSize = 11 });

        if (!string.IsNullOrEmpty(slot.AutoFillContent))
        {
            var preview = slot.AutoFillContent.Length > 80
                ? slot.AutoFillContent[..80] + "..."
                : slot.AutoFillContent;
            layout.Children.Add(new Label
            {
                Text = $"Auto-fill: {preview}",
                TextColor = Color.Parse("#38bdf8"),
                FontSize = 11,
                FontAttributes = FontAttributes.Italic
            });
        }

        var actionsRow = new HorizontalStackLayout { Spacing = 6, Margin = new Thickness(0, 4, 0, 0) };
        bool hasActions = false;

        if (_canManage)
        {
            if (slot.Status is SlotStatus.Open or SlotStatus.Claimed)
            {
                var afBtn = MakeSmallButton("Auto-Fill");
                var capturedSlot1 = slot;
                afBtn.Clicked += async (_, _) => await OnAutoFill(capturedSlot1);
                actionsRow.Children.Add(afBtn);
                hasActions = true;
            }

            var editBtn = MakeSmallButton("Edit");
            var capturedSlot2 = slot;
            editBtn.Clicked += async (_, _) => await OnEditSlot(capturedSlot2);
            actionsRow.Children.Add(editBtn);

            var deleteBtn = MakeSmallButton("Delete");
            var capturedSlot3 = slot;
            deleteBtn.Clicked += async (_, _) => await OnDeleteSlot(capturedSlot3);
            actionsRow.Children.Add(deleteBtn);
            hasActions = true;
        }
        else if (slot.Status == SlotStatus.Open)
        {
            var claimBtn = MakeSmallButton("Claim");
            var capturedSlot4 = slot;
            claimBtn.Clicked += async (_, _) => await OnClaimSlot(capturedSlot4);
            actionsRow.Children.Add(claimBtn);
            hasActions = true;
        }

        if (hasActions)
            layout.Children.Add(actionsRow);

        return layout;
    }

    private static Button MakeSmallButton(string text)
    {
        return new Button
        {
            Text = text,
            BackgroundColor = Color.Parse("#334155"),
            TextColor = Color.Parse("#38bdf8"),
            FontSize = 11,
            CornerRadius = 4,
            HeightRequest = 28,
            Padding = new Thickness(8, 0)
        };
    }

    private static Color GetSlotTypeColor(SlotType type) => type switch
    {
        SlotType.WordOfDay => Color.Parse("#38bdf8"),
        SlotType.Idiom => Color.Parse("#a78bfa"),
        SlotType.Thought => Color.Parse("#fbbf24"),
        SlotType.Announcement => Color.Parse("#f87171"),
        SlotType.Prayer => Color.Parse("#34d399"),
        SlotType.Pledge => Color.Parse("#fb923c"),
        SlotType.Advertisement => Color.Parse("#e879f9"),
        _ => Color.Parse("#64748b")
    };

    private static string GetShortType(SlotType type) => type switch
    {
        SlotType.WordOfDay => "Word",
        SlotType.Idiom => "Idiom",
        SlotType.Thought => "Thought",
        SlotType.Announcement => "Notice",
        SlotType.Prayer => "Prayer",
        SlotType.Pledge => "Pledge",
        SlotType.Advertisement => "Ad",
        _ => "Custom"
    };

    private static Color GetStatusColor(SlotStatus status) => status switch
    {
        SlotStatus.Open => Color.Parse("#34d399"),
        SlotStatus.Claimed => Color.Parse("#fbbf24"),
        SlotStatus.Submitted => Color.Parse("#38bdf8"),
        SlotStatus.Approved => Color.Parse("#22c55e"),
        SlotStatus.Rejected => Color.Parse("#f87171"),
        SlotStatus.AutoFilled => Color.Parse("#a78bfa"),
        _ => Color.Parse("#64748b")
    };

    private async void OnRefresh(object? sender, EventArgs e)
    {
        await LoadData();
        RefreshView.IsRefreshing = false;
    }

    private async void OnNewAssembly(object? sender, EventArgs e)
    {
        var dialog = new AssemblyDialogPage();
        await Navigation.PushModalAsync(dialog);
        var result = await dialog.ShowAsync();
        if (result is null) return;

        using var db = new AppDbContext();
        db.Assemblies.Add(result);
        await db.SaveChangesAsync();
        await LoadData();
    }

    private async Task OnSetEndTime(Assembly assembly)
    {
        var dialog = new EndTimeDialogPage(assembly.EndTime);
        await Navigation.PushModalAsync(dialog);
        var result = await dialog.ShowAsync();
        if (result is null) return;

        using var db = new AppDbContext();
        var tracked = await db.Assemblies.FindAsync(assembly.Id);
        if (tracked is not null)
        {
            tracked.EndTime = result.Value.ToString(@"hh\:mm");
            await db.SaveChangesAsync();
            await LoadData();
        }
    }

    private async Task OnEditAssembly(Assembly assembly)
    {
        var dialog = new AssemblyDialogPage(assembly);
        await Navigation.PushModalAsync(dialog);
        var result = await dialog.ShowAsync();
        if (result is null) return;

        using var db = new AppDbContext();
        var tracked = await db.Assemblies.FindAsync(assembly.Id);
        if (tracked is not null)
        {
            tracked.Title = result.Title;
            tracked.AssemblyDate = result.AssemblyDate;
            tracked.StartTime = result.StartTime;
            tracked.EndTime = result.EndTime;
            tracked.Description = result.Description;
            await db.SaveChangesAsync();
            await LoadData();
        }
    }

    private async Task OnDeleteAssembly(Assembly assembly)
    {
        if (!await DisplayAlert("Delete", $"Delete \"{assembly.Title}\"?", "Delete", "Cancel"))
            return;

        using var db = new AppDbContext();
        var tracked = await db.Assemblies.FindAsync(assembly.Id);
        if (tracked is not null)
        {
            db.Assemblies.Remove(tracked);
            await db.SaveChangesAsync();
            await LoadData();
        }
    }

    private async Task OnAddSlot(Assembly assembly)
    {
        var dialog = new SlotDialogPage(assembly.Id);
        await Navigation.PushModalAsync(dialog);
        var result = await dialog.ShowAsync();
        if (result is null) return;

        using var db = new AppDbContext();
        db.AssemblySlots.Add(result);
        await db.SaveChangesAsync();
        await LoadData();
    }

    private async Task OnEditSlot(AssemblySlot slot)
    {
        var dialog = new SlotDialogPage(slot);
        await Navigation.PushModalAsync(dialog);
        var result = await dialog.ShowAsync();
        if (result is null) return;

        using var db = new AppDbContext();
        var tracked = await db.AssemblySlots.FindAsync(slot.Id);
        if (tracked is not null)
        {
            tracked.SlotType = result.SlotType;
            tracked.Title = result.Title;
            tracked.Description = result.Description;
            tracked.DurationMinutes = result.DurationMinutes;
            tracked.Order = result.Order;
            tracked.StartTime = result.StartTime;
            tracked.EndTime = result.EndTime;
            tracked.AutoFillContent = result.AutoFillContent;
            await db.SaveChangesAsync();
            await LoadData();
        }
    }

    private async Task OnDeleteSlot(AssemblySlot slot)
    {
        if (!await DisplayAlert("Delete", $"Delete slot \"{slot.Title}\"?", "Delete", "Cancel"))
            return;

        using var db = new AppDbContext();
        var tracked = await db.AssemblySlots.FindAsync(slot.Id);
        if (tracked is not null)
        {
            db.AssemblySlots.Remove(tracked);
            await db.SaveChangesAsync();
            await LoadData();
        }
    }

    private async Task OnAutoFill(AssemblySlot slot)
    {
        using var db = new AppDbContext();

        var category = slot.SlotType switch
        {
            SlotType.WordOfDay => LibraryCategory.Word,
            SlotType.Idiom => LibraryCategory.Idiom,
            SlotType.Thought => LibraryCategory.Quote,
            _ => LibraryCategory.Word
        };

        var items = await db.ContentLibrary.Where(c => c.Category == category).ToListAsync();
        if (items.Count == 0)
        {
            await DisplayAlert("No Content", "No library content available for this type.", "OK");
            return;
        }

        var item = items[new Random().Next(items.Count)];
        var tracked = await db.AssemblySlots.FindAsync(slot.Id);
        if (tracked is not null)
        {
            tracked.AutoFillContent = $"{item.Title} \u2014 {item.Body}";
            tracked.Status = SlotStatus.AutoFilled;
            await db.SaveChangesAsync();
        }

        await DisplayAlert("Auto-Filled", $"{item.Title}\n{item.Body}", "OK");
        await LoadData();
    }

    private async Task OnClaimSlot(AssemblySlot slot)
    {
        using var db = new AppDbContext();
        var user = await db.Users.FirstOrDefaultAsync();
        if (user is null) return;

        var tracked = await db.AssemblySlots.FindAsync(slot.Id);
        if (tracked is not null)
        {
            tracked.Status = SlotStatus.Claimed;
            tracked.ClaimedById = user.Id;
            await db.SaveChangesAsync();
        }

        await DisplayAlert("Claimed", $"You claimed \"{slot.Title}\".", "OK");
        await LoadData();
    }
}
