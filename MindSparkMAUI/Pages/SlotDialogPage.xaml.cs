namespace MindSparkMAUI.Pages;

public partial class SlotDialogPage : ContentPage
{
    private readonly TaskCompletionSource<AssemblySlot?> _tcs = new();
    private readonly AssemblySlot? _editSlot;
    private readonly int _assemblyId;

    public SlotDialogPage(int assemblyId)
    {
        InitializeComponent();
        _assemblyId = assemblyId;

        var types = Enum.GetValues(typeof(SlotType)).Cast<SlotType>().ToList();
        TypePicker.ItemsSource = types;
        TypePicker.SelectedIndex = 0;

        StartTimePicker.Time = new TimeSpan(8, 0, 0);
        EndTimePicker.Time = new TimeSpan(8, 3, 0);
    }

    public SlotDialogPage(AssemblySlot editSlot) : this(editSlot.AssemblyId)
    {
        _editSlot = editSlot;
        DialogTitle.Text = "Edit Slot";

        TypePicker.SelectedItem = editSlot.SlotType;
        TitleEntry.Text = editSlot.Title;
        DescriptionEditor.Text = editSlot.Description ?? string.Empty;
        DurationEntry.Text = editSlot.DurationMinutes.ToString();
        OrderEntry.Text = editSlot.Order.ToString();
        if (TimeSpan.TryParse(editSlot.StartTime, out var startTs))
            StartTimePicker.Time = startTs;
        if (TimeSpan.TryParse(editSlot.EndTime, out var endTs))
            EndTimePicker.Time = endTs;
        AutoFillEditor.Text = editSlot.AutoFillContent ?? string.Empty;
    }

    public Task<AssemblySlot?> ShowAsync() => _tcs.Task;

    private async void OnSave(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlert("Error", "Title is required.", "OK");
            return;
        }
        if (TypePicker.SelectedItem is null)
        {
            await DisplayAlert("Error", "Please select a type.", "OK");
            return;
        }

        var slot = _editSlot ?? new AssemblySlot { AssemblyId = _assemblyId };
        slot.SlotType = (SlotType)TypePicker.SelectedItem;
        slot.Title = TitleEntry.Text.Trim();
        slot.Description = string.IsNullOrWhiteSpace(DescriptionEditor.Text)
            ? null
            : DescriptionEditor.Text.Trim();
        slot.DurationMinutes = int.TryParse(DurationEntry.Text, out var dur) ? dur : 3;
        slot.Order = int.TryParse(OrderEntry.Text, out var ord) ? ord : 0;
        slot.StartTime = StartTimePicker.Time.ToString(@"hh\:mm");
        slot.EndTime = EndTimePicker.Time.ToString(@"hh\:mm");
        slot.AutoFillContent = string.IsNullOrWhiteSpace(AutoFillEditor.Text)
            ? null
            : AutoFillEditor.Text.Trim();

        _tcs.TrySetResult(slot);
        await Navigation.PopModalAsync();
    }

    private async void OnCancel(object? sender, EventArgs e)
    {
        _tcs.TrySetResult(null);
        await Navigation.PopModalAsync();
    }
}
