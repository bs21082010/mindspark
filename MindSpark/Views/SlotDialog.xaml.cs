using System.Windows;
using System.Windows.Controls;
using MindSpark.Models;

namespace MindSpark.Views;

public partial class SlotDialog : Window
{
    public SlotType SlotType { get; private set; }
    public new string Title { get; private set; } = "";
    public string Description { get; private set; } = "";
    public int Duration { get; private set; } = 3;
    public int Order { get; private set; } = 1;
    public string StartTime { get; private set; } = "";
    public string EndTime { get; private set; } = "";
    public string AutoFillContent { get; private set; } = "";

    private readonly Dictionary<string, string> _titles = new()
    {
        ["WordOfDay"] = "Word of the Day", ["Idiom"] = "Idiom of the Day",
        ["Thought"] = "Thought for the Day", ["Announcement"] = "Announcements",
        ["Prayer"] = "Opening Prayer", ["Pledge"] = "School Pledge",
        ["Advertisement"] = "Advertisement", ["Custom"] = "Custom Slot"
    };

    public SlotDialog(Assembly assembly, AssemblySlot? existing = null)
    {
        InitializeComponent();
        if (existing != null)
        {
            DlgTitle.Text = "Edit Slot";
            TxtTitle.Text = existing.Title;
            TxtDesc.Text = existing.Description ?? "";
            TxtDuration.Text = existing.DurationMinutes.ToString();
            TxtOrder.Text = existing.Order.ToString();
            TxtStart.Text = existing.StartTime ?? "";
            TxtEnd.Text = existing.EndTime ?? "";
            TxtAutoFill.Text = existing.AutoFillContent ?? "";
            // Select correct type
            foreach (ComboBoxItem item in CmbType.Items)
            {
                if (item.Tag?.ToString() == existing.SlotType.ToString()) { CmbType.SelectedItem = item; break; }
            }
        }
        else
        {
            TxtOrder.Text = "1";
        }
    }

    private void CmbType_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (CmbType.SelectedItem is ComboBoxItem item && item.Tag is string tag)
        {
            TxtTitle.Text = _titles.GetValueOrDefault(tag, "");
        }
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtTitle.Text)) { MessageBox.Show("Title required."); return; }
        if (CmbType.SelectedItem is not ComboBoxItem sel || sel.Tag is not string tag)
        { MessageBox.Show("Select a slot type."); return; }

        SlotType = Enum.Parse<SlotType>(tag);
        Title = TxtTitle.Text.Trim();
        Description = TxtDesc.Text.Trim();
        int.TryParse(TxtDuration.Text, out int dur); Duration = Math.Max(1, dur);
        int.TryParse(TxtOrder.Text, out int ord); Order = Math.Max(1, ord);
        StartTime = TxtStart.Text.Trim();
        EndTime = TxtEnd.Text.Trim();
        AutoFillContent = TxtAutoFill.Text.Trim();
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
