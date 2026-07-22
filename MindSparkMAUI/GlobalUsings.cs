global using Microsoft.Maui;
global using Microsoft.Maui.Controls;
global using MindSparkMAUI;
global using MindSpark.Shared.Data;
global using MindSpark.Shared.Models;
global using MindSparkMAUI.Pages;

namespace MindSparkMAUI;

public static class AppUser
{
    public static User? Current { get; set; }
    public static bool IsTeacher => Current?.Role == UserRole.Teacher || Current?.Role == UserRole.Admin;
}
