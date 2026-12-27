using System.IO;
using System.Windows;
using System.Windows.Threading;
using DesktopChecklist.Models;
using DesktopChecklist.ViewModels;
using DesktopChecklist.Views;

namespace DesktopChecklist.Services;

/// <summary>Owns all notes: opens their windows and saves them when they change.</summary>
public sealed class NoteBoard
{
    private const double Gap = 16;
    private const double CascadeStep = 28;

    private readonly NoteStorage _storage;
    private readonly DispatcherTimer _saveTimer = new() { Interval = TimeSpan.FromMilliseconds(500) };
    private readonly List<NoteViewModel> _notes = [];
    private readonly List<Window> _windows = [];
    private IDisposable? _desktopListener;
    private Point _addNotePosition;

    public NoteBoard(NoteStorage storage)
    {
        _storage = storage;
        _saveTimer.Tick += (_, _) => SaveNow();
    }

    public void Open()
    {
        var state = _storage.Load();
        var workArea = SystemParameters.WorkArea;
        _addNotePosition = new Point(
            state.AddNoteLeft ?? workArea.Right - AddNoteWindow.Size - Gap,
            state.AddNoteTop ?? workArea.Top + Gap);

        foreach (var note in state.Notes)
            Track(new NoteViewModel(note));

        ShowWindows();
        _desktopListener = DesktopLayer.OnDesktopRecreated(ShowWindows);
    }

    /// <summary>Writes pending changes, if there are any.</summary>
    public void SaveNow()
    {
        if (!_saveTimer.IsEnabled)
            return;

        try
        {
            _storage.Save(new BoardState(
                _addNotePosition.X, _addNotePosition.Y, _notes.Select(note => note.ToModel()).ToList()));
            _saveTimer.Stop();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // The file may be locked for a moment. The timer keeps running and tries again.
        }
    }

    private void ScheduleSave()
    {
        _saveTimer.Stop();
        _saveTimer.Start();
    }

    private void ShowWindows()
    {
        foreach (var window in _windows.ToList())
            window.Close();
        _windows.Clear();

        var addNoteWindow = new AddNoteWindow(_addNotePosition);
        addNoteWindow.AddRequested += AddNote;
        addNoteWindow.ExitRequested += Exit;
        addNoteWindow.Moved += position =>
        {
            _addNotePosition = position;
            ScheduleSave();
        };
        Show(addNoteWindow);

        foreach (var note in _notes)
            ShowNote(note);
    }

    private NoteWindow ShowNote(NoteViewModel note)
    {
        var window = new NoteWindow(note);
        window.DeleteRequested += () =>
        {
            _notes.Remove(note);
            window.Close();
            ScheduleSave();
        };
        Show(window);
        return window;
    }

    private void Show(Window window)
    {
        _windows.Add(window);
        window.Closed += (_, _) => _windows.Remove(window);
        window.Show();
    }

    private void AddNote()
    {
        var note = new NoteViewModel(NewNote());
        Track(note);
        ScheduleSave();

        var window = ShowNote(note);
        window.Activate();
        window.FocusTitle();
    }

    /// <summary>Places the new note beside the + note, stepping down so notes do not cover each other.</summary>
    private Note NewNote()
    {
        var left = _addNotePosition.X - NoteWindow.NoteWidth - Gap;
        var top = _addNotePosition.Y;
        if (!WindowPlacement.IsOnScreen(left, top, NoteWindow.NoteWidth))
            left = _addNotePosition.X + AddNoteWindow.Size + Gap;

        while (_notes.Any(note => Math.Abs(note.Left - left) < 1 && Math.Abs(note.Top - top) < 1))
        {
            left -= CascadeStep;
            top += CascadeStep;
        }

        return new Note("", left, top, [new ChecklistItem("", false)]);
    }

    private void Track(NoteViewModel note)
    {
        _notes.Add(note);
        note.Changed += ScheduleSave;
    }

    private void Exit()
    {
        _desktopListener?.Dispose();
        Application.Current.Shutdown();
    }
}
