namespace MindSparkMAUI.Pages;

public partial class AssemblyDialogPage : ContentPage
{
    private readonly TaskCompletionSource<Assembly?> _tcs = new();
    private readonly Assembly? _editAssembly;

    public AssemblyDialogPage()
    {
        InitializeComponent();
        DateDatePicker.Date = DateTime.Today;
        StartTimePicker.Time = new TimeSpan(8, 0, 0);
        EndTimePicker.Time = new TimeSpan(8, 30, 0);
    }

    public AssemblyDialogPage(Assembly editAssembly) : this()
    {
        _editAssembly = editAssembly;
        DialogTitle.Text = "Edit Assembly";
        TitleEntry.Text = editAssembly.Title;
        DateDatePicker.Date = editAssembly.AssemblyDate.ToDateTime(TimeOnly.MinValue);
        if (TimeSpan.TryParse(editAssembly.StartTime, out var startTs))
            StartTimePicker.Time = startTs;
        if (TimeSpan.TryParse(editAssembly.EndTime, out var endTs))
            EndTimePicker.Time = endTs;
        DescriptionEditor.Text = editAssembly.Description ?? string.Empty;
    }

    public Task<Assembly?> ShowAsync() => _tcs.Task;

    private async void OnSave(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlert("Error", "Title is required.", "OK");
            return;
        }

        var assembly = _editAssembly ?? new Assembly();
        assembly.Title = TitleEntry.Text.Trim();
        assembly.AssemblyDate = DateOnly.FromDateTime(DateDatePicker.Date);
        assembly.StartTime = StartTimePicker.Time.ToString(@"hh\:mm");
        assembly.EndTime = EndTimePicker.Time.ToString(@"hh\:mm");
        assembly.Description = string.IsNullOrWhiteSpace(DescriptionEditor.Text)
            ? null
            : DescriptionEditor.Text.Trim();

        _tcs.TrySetResult(assembly);
        await Navigation.PopModalAsync();
    }

    private async void OnCancel(object? sender, EventArgs e)
    {
        _tcs.TrySetResult(null);
        await Navigation.PopModalAsync();
    }
}
