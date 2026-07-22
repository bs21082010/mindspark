using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using MindSpark.Data;
using MindSpark.Models;
using MindSpark.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace MindSpark.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow(User user)
    {
        InitializeComponent();
        _vm = new MainViewModel(user);
        LblAvatar.Text = user.FullName.Length > 0 ? user.FullName[0].ToString().ToUpper() : "?";
        LblName.Text = user.FullName;
        LblRole.Text = user.Role == UserRole.Admin ? "Admin" : user.Role == UserRole.Teacher
            ? $"{user.TeacherType} Teacher" : "Student";
        ShowDashboard();
    }

    private void Nav_Click(object sender, RoutedEventArgs e)
    {
        if (NavDashboard.IsChecked == true) ShowDashboard();
        else if (NavTimeline.IsChecked == true) ShowTimeline();
        else if (NavSubmissions.IsChecked == true) ShowSubmissions();
        else if (NavLibrary.IsChecked == true) ShowLibrary();
        else if (NavBadges.IsChecked == true) ShowBadges();
    }

    private void UserPanel_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("Log out?", "MindSpark", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            var login = new LoginWindow();
            login.Show();
            Close();
        }
    }

    private void ClearContent()
    {
        ContentPanel.Children.Clear();
        _vm.LoadPage();
    }

    private void ShowDashboard()
    {
        PageTitle.Text = "Dashboard";
        ClearContent();

        // Stats
        var stats = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 16) };
        stats.Children.Add(CreateStatCard($"{_vm.Assemblies.Count}", "Assemblies", "#38bdf8"));
        stats.Children.Add(CreateStatCard($"{_vm.CurrentUser.Points}", "Points", "#22c55e"));
        stats.Children.Add(CreateStatCard(_vm.IsTeacher ? "Teacher" : "Student", "Role", "#a78bfa"));
        ContentPanel.Children.Add(stats);

        // Recent assemblies
        ContentPanel.Children.Add(new TextBlock { Text = "Recent Assemblies", FontSize = 16, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#e2e8f0")), Margin = new Thickness(0, 0, 0, 8) });
        foreach (var a in _vm.Assemblies.Take(5))
            ContentPanel.Children.Add(CreateAssemblyCard(a));

        if (_vm.Assemblies.Count == 0)
            ContentPanel.Children.Add(new TextBlock { Text = "No assemblies yet. Go to Timeline to create one.", Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748b")), Margin = new Thickness(0, 8, 0, 0) });
    }

    private void ShowTimeline()
    {
        PageTitle.Text = "Timeline";
        ClearContent();

        if (_vm.IsTeacher)
        {
            var btn = new Button { Content = "+ New Assembly", Style = (Style)FindResource("AccentBtn"), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 12) };
            btn.Click += (s, e) => CreateAssembly();
            ContentPanel.Children.Add(btn);
        }

        foreach (var a in _vm.Assemblies)
        {
            var card = CreateAssemblyCard(a);
            var sp = (StackPanel)card.Child!;

            var btnPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };

            var viewBtn = new Button { Content = "View Slots", Style = (Style)FindResource("OutlineBtn"), Margin = new Thickness(0, 0, 6, 0) };
            viewBtn.Click += (s, e) => { _vm.SelectedAssembly = a; ShowSlots(a); };
            btnPanel.Children.Add(viewBtn);

            if (_vm.IsTeacher)
            {
                var delBtn = new Button { Content = "Delete", Style = (Style)FindResource("DangerBtn") };
                delBtn.Click += (s, e) => DeleteAssembly(a);
                btnPanel.Children.Add(delBtn);
            }

            sp.Children.Add(btnPanel);
            ContentPanel.Children.Add(card);
        }
    }

    private void ShowSlots(Assembly assembly)
    {
        PageTitle.Text = $"{assembly.Title} — Slots";
        ClearContent();

        var backBtn = new Button { Content = "Back to Timeline", Style = (Style)FindResource("OutlineBtn"), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 12) };
        backBtn.Click += (s, e) => ShowTimeline();
        ContentPanel.Children.Add(backBtn);

        if (_vm.IsTeacher)
        {
            var addBtn = new Button { Content = "+ Add Slot", Style = (Style)FindResource("AccentBtn"), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 12) };
            addBtn.Click += (s, e) => AddSlot(assembly);
            ContentPanel.Children.Add(addBtn);
        }

        _vm.LoadSlots();
        foreach (var slot in _vm.Slots)
        {
            var card = CreateSlotCard(slot, assembly);
            ContentPanel.Children.Add(card);
        }

        if (_vm.Slots.Count == 0)
            ContentPanel.Children.Add(new TextBlock { Text = "No slots yet. Add slots to build your assembly.", Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748b")) });
    }

    private void ShowSubmissions()
    {
        PageTitle.Text = "Submissions";
        ClearContent();
        _vm.LoadSubmissions();

        foreach (var sub in _vm.Submissions)
        {
            var card = new Border { Style = (Style)FindResource("CardStyle") };
            var sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = sub.Title, FontSize = 14, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#e2e8f0")) });
            sp.Children.Add(new TextBlock { Text = sub.Body.Length > 120 ? sub.Body[..120] + "..." : sub.Body, FontSize = 12, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94a3b8")), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) });
            sp.Children.Add(new TextBlock { Text = $"By {sub.Author?.FullName} · {sub.Status} · {sub.CreatedAt:MMM dd, yyyy}", FontSize = 11, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748b")), Margin = new Thickness(0, 6, 0, 0) });
            card.Child = sp;
            ContentPanel.Children.Add(card);
        }
    }

    private void ShowLibrary()
    {
        PageTitle.Text = "Content Library";
        ClearContent();
        _vm.LoadLibrary();

        var categories = _vm.Library.GroupBy(l => l.Category);
        foreach (var cat in categories)
        {
            ContentPanel.Children.Add(new TextBlock { Text = cat.Key.ToString(), FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#38bdf8")), Margin = new Thickness(0, 8, 0, 6) });
            foreach (var item in cat)
            {
                var card = new Border { Style = (Style)FindResource("CardStyle") };
                var sp = new StackPanel();
                sp.Children.Add(new TextBlock { Text = item.Title, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#e2e8f0")) });
                sp.Children.Add(new TextBlock { Text = item.Body, FontSize = 12, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94a3b8")), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
                card.Child = sp;
                ContentPanel.Children.Add(card);
            }
        }
    }

    private void ShowBadges()
    {
        PageTitle.Text = "Badges";
        ClearContent();
        _vm.LoadBadges();

        var wrap = new WrapPanel();
        foreach (var b in _vm.Badges)
        {
            var card = new Border { Style = (Style)FindResource("CardStyle"), Width = 180, Margin = new Thickness(0, 0, 8, 8) };
            var sp = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
            sp.Children.Add(new TextBlock { Text = "⭐", FontSize = 28, HorizontalAlignment = HorizontalAlignment.Center });
            sp.Children.Add(new TextBlock { Text = b.Name, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#e2e8f0")), HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 0) });
            sp.Children.Add(new TextBlock { Text = b.Description, FontSize = 11, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94a3b8")), TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 2, 0, 0) });
            card.Child = sp;
            wrap.Children.Add(card);
        }
        ContentPanel.Children.Add(wrap);
    }

    private Border CreateAssemblyCard(Assembly a)
    {
        var card = new Border { Style = (Style)FindResource("CardStyle") };
        var sp = new StackPanel();
        sp.Children.Add(new TextBlock { Text = a.Title, FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#e2e8f0")) });

        var timeStr = a.EndTime != null ? $"{a.AssemblyDate} {a.StartTime} — {a.EndTime}" : $"{a.AssemblyDate} {a.StartTime}";
        sp.Children.Add(new TextBlock { Text = timeStr, FontSize = 12, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748b")), Margin = new Thickness(0, 2, 0, 0) });

        if (!string.IsNullOrEmpty(a.Description))
            sp.Children.Add(new TextBlock { Text = a.Description, FontSize = 12, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94a3b8")), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) });

        card.Child = sp;
        return card;
    }

    private Border CreateSlotCard(AssemblySlot slot, Assembly assembly)
    {
        var card = new Border { Style = (Style)FindResource("CardStyle") };
        var sp = new StackPanel();

        var typeStr = slot.SlotType.ToString();
        var titleRow = new StackPanel { Orientation = Orientation.Horizontal };
        titleRow.Children.Add(new TextBlock
        {
            Text = $"[{typeStr}]", FontSize = 11, FontWeight = FontWeights.SemiBold,
            Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#38bdf8")),
            VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0)
        });
        titleRow.Children.Add(new TextBlock
        {
            Text = slot.Title, FontSize = 14, FontWeight = FontWeights.SemiBold,
            Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#e2e8f0"))
        });
        sp.Children.Add(titleRow);

        var timeInfo = $"Slot #{slot.Order}";
        if (slot.StartTime != null && slot.EndTime != null) timeInfo += $" · {slot.StartTime} — {slot.EndTime}";
        else timeInfo += $" · {slot.DurationMinutes} min";
        sp.Children.Add(new TextBlock { Text = timeInfo, FontSize = 11, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748b")), Margin = new Thickness(0, 2, 0, 0) });

        sp.Children.Add(new TextBlock { Text = $"Status: {slot.Status}", FontSize = 11, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(slot.Status == SlotStatus.Open ? "#22c55e" : "#f59e0b")), Margin = new Thickness(0, 2, 0, 0) });

        if (!string.IsNullOrEmpty(slot.AutoFillContent))
            sp.Children.Add(new TextBlock { Text = slot.AutoFillContent, FontSize = 12, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#38bdf8")), FontStyle = FontStyles.Italic, Margin = new Thickness(0, 4, 0, 0), TextWrapping = TextWrapping.Wrap });

        if (!string.IsNullOrEmpty(slot.Description))
            sp.Children.Add(new TextBlock { Text = slot.Description, FontSize = 12, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94a3b8")), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) });

        // Action buttons
        var btnPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };

        // End Time button for ALL content types
        var endTimeBtn = new Button { Content = slot.EndTime != null ? $"End: {slot.EndTime}" : "Set End Time",
            Style = (Style)FindResource("OutlineBtn"), Margin = new Thickness(0, 0, 6, 0) };
        endTimeBtn.Click += (s, e) => SetEndTime(slot, assembly);
        btnPanel.Children.Add(endTimeBtn);

        if (slot.Status == SlotStatus.Open && !_vm.IsTeacher)
        {
            var claimBtn = new Button { Content = "Claim", Style = (Style)FindResource("AccentBtn"), Margin = new Thickness(0, 0, 6, 0) };
            claimBtn.Click += (s, e) => ClaimSlot(slot, assembly);
            btnPanel.Children.Add(claimBtn);
        }

        if (_vm.IsTeacher)
        {
            var autoBtn = new Button { Content = "Auto-Fill", Style = (Style)FindResource("OutlineBtn"), Margin = new Thickness(0, 0, 6, 0) };
            autoBtn.Click += (s, e) => AutoFillSlot(slot, assembly);
            btnPanel.Children.Add(autoBtn);

            var editBtn = new Button { Content = "Edit", Style = (Style)FindResource("OutlineBtn"), Margin = new Thickness(0, 0, 6, 0) };
            editBtn.Click += (s, e) => EditSlot(slot, assembly);
            btnPanel.Children.Add(editBtn);

            var delBtn = new Button { Content = "Delete", Style = (Style)FindResource("DangerBtn") };
            delBtn.Click += (s, e) => DeleteSlot(slot, assembly);
            btnPanel.Children.Add(delBtn);
        }

        if (btnPanel.Children.Count > 0) sp.Children.Add(btnPanel);
        card.Child = sp;
        return card;
    }

    private Border CreateStatCard(string value, string label, string color)
    {
        var card = new Border
        {
            Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1e293b")),
            CornerRadius = new CornerRadius(8), Padding = new Thickness(16), Margin = new Thickness(0, 0, 8, 0),
            MinWidth = 120
        };
        var sp = new StackPanel();
        sp.Children.Add(new TextBlock { Text = value, FontSize = 22, FontWeight = FontWeights.Bold, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)), HorizontalAlignment = HorizontalAlignment.Center });
        sp.Children.Add(new TextBlock { Text = label, FontSize = 11, Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748b")), HorizontalAlignment = HorizontalAlignment.Center });
        card.Child = sp;
        return card;
    }

    // --- CRUD Operations ---

    private void CreateAssembly()
    {
        var dialog = new AssemblyDialog();
        if (dialog.ShowDialog() == true)
        {
            using var db = new AppDbContext();
            db.Assemblies.Add(new Assembly
            {
                Title = dialog.Title, AssemblyDate = DateOnly.Parse(dialog.Date),
                StartTime = dialog.StartTime, EndTime = dialog.EndTime, Description = dialog.Description
            });
            db.SaveChanges();
            _vm.LoadAssemblies();
            ShowTimeline();
        }
    }

    private void DeleteAssembly(Assembly a)
    {
        if (MessageBox.Show($"Delete \"{a.Title}\" and all its slots?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            using var db = new AppDbContext();
            db.AssemblySlots.RemoveRange(db.AssemblySlots.Where(s => s.AssemblyId == a.Id));
            db.Assemblies.Remove(db.Assemblies.Find(a.Id)!);
            db.SaveChanges();
            _vm.LoadAssemblies();
            ShowTimeline();
        }
    }

    private void AddSlot(Assembly assembly)
    {
        var dialog = new SlotDialog(assembly);
        if (dialog.ShowDialog() == true)
        {
            using var db = new AppDbContext();
            var nextOrder = db.AssemblySlots.Where(s => s.AssemblyId == assembly.Id).Select(s => s.Order).DefaultIfEmpty(0).Max() + 1;
            db.AssemblySlots.Add(new AssemblySlot
            {
                AssemblyId = assembly.Id, SlotType = dialog.SlotType, Title = dialog.Title,
                Description = dialog.Description, Order = nextOrder, DurationMinutes = dialog.Duration,
                StartTime = dialog.StartTime, EndTime = dialog.EndTime, AutoFillContent = dialog.AutoFillContent
            });
            db.SaveChanges();
            _vm.LoadSlots();
            ShowSlots(assembly);
        }
    }

    private void EditSlot(AssemblySlot slot, Assembly assembly)
    {
        var dialog = new SlotDialog(assembly, slot);
        if (dialog.ShowDialog() == true)
        {
            using var db = new AppDbContext();
            var s = db.AssemblySlots.Find(slot.Id)!;
            s.SlotType = dialog.SlotType; s.Title = dialog.Title; s.Description = dialog.Description;
            s.DurationMinutes = dialog.Duration; s.StartTime = dialog.StartTime; s.EndTime = dialog.EndTime;
            s.AutoFillContent = dialog.AutoFillContent;
            db.SaveChanges();
            _vm.LoadSlots();
            ShowSlots(assembly);
        }
    }

    private void DeleteSlot(AssemblySlot slot, Assembly assembly)
    {
        if (MessageBox.Show($"Delete slot \"{slot.Title}\"?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            using var db = new AppDbContext();
            db.AssemblySlots.Remove(db.AssemblySlots.Find(slot.Id)!);
            db.SaveChanges();
            _vm.LoadSlots();
            ShowSlots(assembly);
        }
    }

    private void ClaimSlot(AssemblySlot slot, Assembly assembly)
    {
        using var db = new AppDbContext();
        var s = db.AssemblySlots.Find(slot.Id)!;
        s.ClaimedById = _vm.CurrentUser.Id;
        s.Status = SlotStatus.Claimed;
        db.SaveChanges();
        _vm.LoadSlots();
        ShowSlots(assembly);
    }

    private void AutoFillSlot(AssemblySlot slot, Assembly assembly)
    {
        using var db = new AppDbContext();
        var s = db.AssemblySlots.Find(slot.Id)!;

        var defaults = new Dictionary<SlotType, string>
        {
            { SlotType.WordOfDay, "Ephemeral — Lasting for a very short time." },
            { SlotType.Idiom, "Break the ice — To initiate conversation in an awkward situation." },
            { SlotType.Thought, "The only way to do great work is to love what you do. — Steve Jobs" },
            { SlotType.Announcement, "No announcements today." },
            { SlotType.Prayer, "Let us be grateful for this new day." },
            { SlotType.Pledge, "I pledge to do my best today." },
            { SlotType.Advertisement, "Join our school clubs! Visit the main office for more information." },
        };
        s.AutoFillContent = defaults.GetValueOrDefault(slot.SlotType, "Content pending");
        s.Status = SlotStatus.AutoFilled;
        db.SaveChanges();
        _vm.LoadSlots();
        ShowSlots(assembly);
    }

    private void SetEndTime(AssemblySlot slot, Assembly assembly)
    {
        var dialog = new EndTimeDialog(slot.EndTime ?? "");
        if (dialog.ShowDialog() == true)
        {
            using var db = new AppDbContext();
            var s = db.AssemblySlots.Find(slot.Id)!;
            s.EndTime = dialog.SelectedTime;
            db.SaveChanges();
            _vm.LoadSlots();
            ShowSlots(assembly);
        }
    }
}
