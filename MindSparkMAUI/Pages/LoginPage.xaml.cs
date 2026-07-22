using MindSpark.Shared.Data;

namespace MindSparkMAUI.Pages;

public partial class LoginPage : ContentPage
{
    private bool _isSignInMode = true;

    public LoginPage()
    {
        InitializeComponent();
        SeedData.Initialize(new AppDbContext());
        PopulateRolePicker();
    }

    private void PopulateRolePicker()
    {
        RegRolePicker.ItemsSource = new List<string> { "Student", "Teacher" };
        RegTeacherTypePicker.ItemsSource = new List<string> { "PGT", "TGT" };
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }

    private void HideError()
    {
        ErrorLabel.IsVisible = false;
    }

    private void OnSignInTabClicked(object? sender, EventArgs e)
    {
        if (_isSignInMode) return;
        _isSignInMode = true;
        HideError();

        SignInTabBtn.BackgroundColor = Color.Parse("#38bdf8");
        SignInTabBtn.TextColor = Color.Parse("#0f172a");
        RegisterTabBtn.BackgroundColor = Colors.Transparent;
        RegisterTabBtn.TextColor = Color.Parse("#94a3b8");

        SignInForm.IsVisible = true;
        RegisterForm.IsVisible = false;
        UpdateToggleText();
    }

    private void OnRegisterTabClicked(object? sender, EventArgs e)
    {
        if (!_isSignInMode) return;
        _isSignInMode = false;
        HideError();

        RegisterTabBtn.BackgroundColor = Color.Parse("#38bdf8");
        RegisterTabBtn.TextColor = Color.Parse("#0f172a");
        SignInTabBtn.BackgroundColor = Colors.Transparent;
        SignInTabBtn.TextColor = Color.Parse("#94a3b8");

        RegisterForm.IsVisible = true;
        SignInForm.IsVisible = false;
        UpdateToggleText();
    }

    private void OnToggleTapped(object? sender, TappedEventArgs e)
    {
        if (_isSignInMode)
            OnRegisterTabClicked(sender!, EventArgs.Empty);
        else
            OnSignInTabClicked(sender!, EventArgs.Empty);
    }

    private void UpdateToggleText()
    {
        if (_isSignInMode)
        {
            ((FormattedString)ToggleLabel.FormattedText).Spans[0].Text = "Don't have an account? ";
            ToggleSpan.Text = "Register";
        }
        else
        {
            ((FormattedString)ToggleLabel.FormattedText).Spans[0].Text = "Already have an account? ";
            ToggleSpan.Text = "Sign In";
        }
    }

    private void OnRoleChanged(object? sender, EventArgs e)
    {
        if (RegRolePicker.SelectedIndex < 0) return;

        var selected = RegRolePicker.SelectedItem?.ToString();
        TeacherTypeSection.IsVisible = selected == "Teacher";

        if (selected == "Teacher")
        {
            RegTeacherTypePicker.SelectedIndex = 0;
        }
        else
        {
            RegTeacherTypePicker.SelectedIndex = -1;
        }
    }

    private async void OnSignInClicked(object? sender, EventArgs e)
    {
        HideError();

        var username = SignInUsername.Text?.Trim() ?? "";
        var password = SignInPassword.Text ?? "";

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ShowError("Please enter both username and password.");
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var user = db.Users.FirstOrDefault(u => u.Username == username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                ShowError("Invalid username or password.");
                return;
            }

            AppUser.Current = user;
            await Shell.Current.GoToAsync("//main");
        }
        catch (Exception ex)
        {
            ShowError($"Sign in failed: {ex.Message}");
        }
    }

    private async void OnRegisterClicked(object? sender, EventArgs e)
    {
        HideError();

        var fullName = RegFullName.Text?.Trim() ?? "";
        var email = RegEmail.Text?.Trim() ?? "";
        var username = RegUsername.Text?.Trim() ?? "";
        var password = RegPassword.Text ?? "";
        var roleIndex = RegRolePicker.SelectedIndex;

        if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) ||
            string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ShowError("Please fill in all fields.");
            return;
        }

        if (!email.Contains("@") || !email.Contains("."))
        {
            ShowError("Please enter a valid email address.");
            return;
        }

        if (password.Length < 4)
        {
            ShowError("Password must be at least 4 characters.");
            return;
        }

        if (roleIndex < 0)
        {
            ShowError("Please select a role.");
            return;
        }

        var role = roleIndex == 0 ? UserRole.Student : UserRole.Teacher;
        TeacherType? teacherType = null;

        if (role == UserRole.Teacher)
        {
            if (RegTeacherTypePicker.SelectedIndex < 0)
            {
                ShowError("Please select a teacher type.");
                return;
            }
            teacherType = RegTeacherTypePicker.SelectedIndex == 0 ? TeacherType.PGT : TeacherType.TGT;
        }

        try
        {
            using var db = new AppDbContext();

            if (db.Users.Any(u => u.Username == username))
            {
                ShowError("Username already taken.");
                return;
            }

            if (db.Users.Any(u => u.Email == email))
            {
                ShowError("Email already registered.");
                return;
            }

            var user = new User
            {
                FullName = fullName,
                Email = email,
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role,
                TeacherType = teacherType,
                Points = 0,
                CreatedAt = DateTime.UtcNow
            };

            db.Users.Add(user);
            db.SaveChanges();

            AppUser.Current = user;
            await Shell.Current.GoToAsync("//main");
        }
        catch (Exception ex)
        {
            ShowError($"Registration failed: {ex.Message}");
        }
    }
}
