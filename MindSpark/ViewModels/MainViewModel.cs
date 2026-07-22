using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using MindSpark.Data;
using MindSpark.Models;

namespace MindSpark.ViewModels;

public class MainViewModel : BaseViewModel
{
    private string _currentPage = "Dashboard";
    private Assembly? _selectedAssembly;

    public User CurrentUser { get; }
    public ObservableCollection<Assembly> Assemblies { get; } = new();
    public ObservableCollection<AssemblySlot> Slots { get; } = new();
    public ObservableCollection<ContentSubmission> Submissions { get; } = new();
    public ObservableCollection<ContentLibraryItem> Library { get; } = new();
    public ObservableCollection<Badge> Badges { get; } = new();

    public string CurrentPage { get => _currentPage; set { SetField(ref _currentPage, value); LoadPage(); } }
    public Assembly? SelectedAssembly { get => _selectedAssembly; set { SetField(ref _selectedAssembly, value); LoadSlots(); } }
    public bool IsTeacher => CurrentUser.Role == UserRole.Teacher || CurrentUser.Role == UserRole.Admin;
    public bool IsAdmin => CurrentUser.Role == UserRole.Admin;

    public MainViewModel(User user)
    {
        CurrentUser = user;
        LoadAssemblies();
        LoadLibrary();
    }

    public void LoadAssemblies()
    {
        Assemblies.Clear();
        using var db = new AppDbContext();
        foreach (var a in db.Assemblies.OrderByDescending(a => a.AssemblyDate).ToList())
            Assemblies.Add(a);
    }

    public void LoadSlots()
    {
        Slots.Clear();
        if (SelectedAssembly == null) return;
        using var db = new AppDbContext();
        foreach (var s in db.AssemblySlots.Where(s => s.AssemblyId == SelectedAssembly.Id).OrderBy(s => s.Order).ToList())
            Slots.Add(s);
    }

    public void LoadSubmissions()
    {
        Submissions.Clear();
        using var db = new AppDbContext();
        foreach (var s in db.ContentSubmissions.Include(c => c.Author).OrderByDescending(c => c.CreatedAt).ToList())
            Submissions.Add(s);
    }

    public void LoadLibrary()
    {
        Library.Clear();
        using var db = new AppDbContext();
        foreach (var item in db.ContentLibrary.ToList())
            Library.Add(item);
    }

    public void LoadBadges()
    {
        Badges.Clear();
        using var db = new AppDbContext();
        foreach (var b in db.Badges.ToList())
            Badges.Add(b);
    }

    public void LoadPage()
    {
        if (CurrentPage == "Submissions") LoadSubmissions();
        if (CurrentPage == "Library") LoadLibrary();
        if (CurrentPage == "Badges") LoadBadges();
        if (CurrentPage == "Timeline") LoadAssemblies();
    }
}
