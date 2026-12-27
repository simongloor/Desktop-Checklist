using System.IO;
using System.Windows;
using DesktopChecklist.Services;

namespace DesktopChecklist;

public partial class App : Application
{
    // Debug builds keep their own data and never register for startup,
    // so development does not touch the installed app.
#if DEBUG
    private const string AppName = "Desktop-Checklist-Debug";
#else
    private const string AppName = "Desktop-Checklist";
#endif

    private Mutex? _instanceLock;
    private NoteBoard? _board;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _instanceLock = new Mutex(true, $@"Local\{AppName}", out var isFirstInstance);
        if (!isFirstInstance)
        {
            Shutdown();
            return;
        }

#if !DEBUG
        StartupRegistration.Register(AppName);
#endif

        var dataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), AppName);
        _board = new NoteBoard(new NoteStorage(dataFolder));
        _board.Open();
    }

    protected override void OnSessionEnding(SessionEndingCancelEventArgs e)
    {
        _board?.SaveNow();
        base.OnSessionEnding(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _board?.SaveNow();
        _instanceLock?.Dispose();
        base.OnExit(e);
    }
}
