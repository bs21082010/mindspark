using System.Windows;
using System.Windows.Controls;

namespace MindSpark.Views;

public partial class EndTimeDialog : Window
{
    public string SelectedTime { get; private set; } = "";

    public EndTimeDialog(string currentEndTime)
    {
        InitializeComponent();
        TxtTime.Text = currentEndTime;
    }

    private void TxtTime_Changed(object sender, TextChangedEventArgs e)
    {
        var text = TxtTime.Text;
        var digits = new string(text.Where(c => char.IsDigit(c)).ToArray());
        if (digits.Length >= 3)
        {
            TxtTime.Text = digits[..2] + ":" + digits[2..Math.Min(4, digits.Length)];
            TxtTime.CaretIndex = TxtTime.Text.Length;
        }
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        var time = TxtTime.Text.Trim();
        if (!string.IsNullOrEmpty(time) && !System.Text.RegularExpressions.Regex.IsMatch(time, @"^\d{2}:\d{2}$"))
        {
            MessageBox.Show("Enter time as HH:MM (e.g. 09:30)");
            return;
        }
        SelectedTime = time;
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
