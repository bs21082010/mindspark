namespace MindSparkMAUI.Pages;

public partial class EndTimeDialogPage : ContentPage
{
    private readonly TaskCompletionSource<TimeOnly?> _tcs = new();

    public EndTimeDialogPage()
    {
        InitializeComponent();
    }

    public EndTimeDialogPage(string? currentTime) : this()
    {
        if (TimeSpan.TryParse(currentTime, out var ts))
            EndTimePicker.Time = ts;
    }

    public Task<TimeOnly?> ShowAsync() => _tcs.Task;

    private async void OnOk(object? sender, EventArgs e)
    {
        _tcs.TrySetResult(TimeOnly.FromTimeSpan(EndTimePicker.Time));
        await Navigation.PopModalAsync();
    }

    private async void OnCancel(object? sender, EventArgs e)
    {
        _tcs.TrySetResult(null);
        await Navigation.PopModalAsync();
    }
}
