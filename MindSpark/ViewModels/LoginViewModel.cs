using System.Windows;
using MindSpark.Data;
using MindSpark.Models;
using Microsoft.EntityFrameworkCore;

namespace MindSpark.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private string _username = "";
    private string _password = "";
    private string _fullName = "";
    private string _email = "";
    private string _role = "Student";
    private string _teacherType = "";
    private string _grade = "";
    private string _error = "";
    private bool _isRegister;

    public string Username { get => _username; set => SetField(ref _username, value); }
    public string Password { get => _password; set => SetField(ref _password, value); }
    public string FullName { get => _fullName; set => SetField(ref _fullName, value); }
    public string Email { get => _email; set => SetField(ref _email, value); }
    public string Role { get => _role; set { SetField(ref _role, value); OnPropertyChanged(nameof(IsTeacherRole)); } }
    public string TeacherType { get => _teacherType; set => SetField(ref _teacherType, value); }
    public string Grade { get => _grade; set => SetField(ref _grade, value); }
    public string Error { get => _error; set => SetField(ref _error, value); }
    public bool IsRegister { get => _isRegister; set { SetField(ref _isRegister, value); OnPropertyChanged(nameof(IsTeacherRole)); } }
    public bool IsTeacherRole => IsRegister && Role == "Teacher";

    public string[] Roles { get; } = new[] { "Student", "Teacher" };
    public string[] TeacherTypes { get; } = new[] { "PGT", "TGT" };

    public User? LoggedInUser { get; private set; }

    public void ToggleMode()
    {
        IsRegister = !IsRegister;
        Error = "";
        Username = ""; Password = ""; FullName = ""; Email = ""; Grade = ""; TeacherType = "";
        Role = "Student";
    }

    public bool Submit()
    {
        Error = "";
        using var db = new AppDbContext();
        SeedData.Initialize(db);

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password)) return false;
        if (IsRegister)
        {
            if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Email))
            { Error = "All fields are required."; return false; }
            if (db.Users.Any(u => u.Username == Username || u.Email == Email))
            { Error = "Username or email already exists."; return false; }

            var user = new User
            {
                Username = Username.Trim(), Email = Email.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(Password),
                FullName = FullName.Trim(),
                Role = Role == "Teacher" ? UserRole.Teacher : UserRole.Student,
                TeacherType = IsTeacherRole && !string.IsNullOrEmpty(TeacherType)
                    ? (TeacherType?)Enum.Parse<TeacherType>(TeacherType) : null,
                Grade = string.IsNullOrWhiteSpace(Grade) ? null : Grade.Trim()
            };
            db.Users.Add(user);
            db.SaveChanges();
            LoggedInUser = user;
        }
        else
        {
            var user = db.Users.FirstOrDefault(u => u.Username == Username.Trim());
            if (user == null || !BCrypt.Net.BCrypt.Verify(Password, user.PasswordHash))
            { Error = "Invalid credentials."; return false; }
            LoggedInUser = user;
        }
        return true;
    }
}
