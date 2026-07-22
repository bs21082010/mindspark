using System.Windows;

namespace MindSpark.Views;

public partial class AssemblyDialog : Window
{
    public new string Title { get; private set; } = "";
    public string Date { get; private set; } = "";
    public string StartTime { get; private set; } = "";
    public string EndTime { get; private set; } = "";
    public string Description { get; private set; } = "";

    public AssemblyDialog()
    {
        InitializeComponent();
        DpDate.SelectedDate = DateTime.Today;
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtTitle.Text)) { MessageBox.Show("Title required."); return; }
        if (DpDate.SelectedDate == null) { MessageBox.Show("Date required."); return; }
        Title = TxtTitle.Text.Trim();
        Date = DpDate.SelectedDate.Value.ToString("yyyy-MM-dd");
        StartTime = TxtStart.Text.Trim();
        EndTime = TxtEnd.Text.Trim();
        Description = TxtDesc.Text.Trim();
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
