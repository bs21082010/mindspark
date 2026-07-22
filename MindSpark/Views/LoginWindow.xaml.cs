using System.Windows;
using System.Windows.Controls;
using MindSpark.ViewModels;

namespace MindSpark.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _vm = new();
    private bool _isLogin = true;

    public LoginWindow()
    {
        InitializeComponent();
        _vm.IsRegister = false;
        SetRegisterFields(false);
    }

    private void SetRegisterFields(bool show)
    {
        var vis = show ? Visibility.Visible : Visibility.Collapsed;
        TxtFullName.Visibility = vis;
        TxtEmail.Visibility = vis;
        CmbRole.Visibility = vis;
        CmbTeacherType.Visibility = vis;
    }

    private void BtnSignIn_Click(object sender, RoutedEventArgs e)
    {
        _isLogin = true;
        _vm.IsRegister = false;
        SetRegisterFields(false);
        BtnSubmit.Content = "Sign In";
        BtnSignIn.FontWeight = FontWeights.SemiBold;
        BtnRegister.FontWeight = FontWeights.Normal;
        TxtError.Visibility = Visibility.Collapsed;
    }

    private void BtnRegister_Click(object sender, RoutedEventArgs e)
    {
        _isLogin = false;
        _vm.IsRegister = true;
        SetRegisterFields(true);
        BtnSubmit.Content = "Create Account";
        BtnRegister.FontWeight = FontWeights.SemiBold;
        BtnSignIn.FontWeight = FontWeights.Normal;
        TxtError.Visibility = Visibility.Collapsed;
    }

    private void CmbRole_Changed(object sender, SelectionChangedEventArgs e)
    {
        CmbTeacherType.Visibility = CmbRole.SelectedIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void BtnSubmit_Click(object sender, RoutedEventArgs e)
    {
        _vm.Username = TxtUsername.Text;
        _vm.Password = TxtPassword.Password;

        if (!_isLogin)
        {
            _vm.FullName = TxtFullName.Text;
            _vm.Email = TxtEmail.Text;
            _vm.Role = CmbRole.SelectedIndex == 1 ? "Teacher" : "Student";
            _vm.TeacherType = CmbTeacherType.SelectedIndex == 0 ? "PGT" : "TGT";
        }

        if (_vm.Submit())
        {
            var main = new MainWindow(_vm.LoggedInUser!);
            main.Show();
            Close();
        }
        else
        {
            TxtError.Text = _vm.Error;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}
