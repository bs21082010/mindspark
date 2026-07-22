using MindSpark.Shared.Data;

namespace MindSparkMAUI;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        using var db = new AppDbContext();
        SeedData.Initialize(db);
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
