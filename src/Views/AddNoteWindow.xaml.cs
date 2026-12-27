using System.Windows;
using System.Windows.Input;
using DesktopChecklist.Services;

namespace DesktopChecklist.Views;

/// <summary>The small + note. A click adds a sticky note, a drag moves it.</summary>
public partial class AddNoteWindow : Window
{
    public const double Size = 48;

    private Point _mouseDownPosition;

    public AddNoteWindow(Point position)
    {
        InitializeComponent();
        Width = Size;
        Height = Size;
        WindowPlacement.Place(this, position.X, position.Y, Size, Size);
        DesktopLayer.Attach(this);
        LocationChanged += (_, _) => Moved?.Invoke(new Point(Left, Top));
    }

    public event Action? AddRequested;
    public event Action? ExitRequested;
    public event Action<Point>? Moved;

    private void OnAddClick(object sender, RoutedEventArgs e) => AddRequested?.Invoke();

    private void OnExitClick(object sender, RoutedEventArgs e) => ExitRequested?.Invoke();

    private void OnMouseDown(object sender, MouseButtonEventArgs e) => _mouseDownPosition = e.GetPosition(this);

    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (!AddButton.IsPressed || e.LeftButton != MouseButtonState.Pressed)
            return;

        var distance = e.GetPosition(this) - _mouseDownPosition;
        if (Math.Abs(distance.X) < SystemParameters.MinimumHorizontalDragDistance
            && Math.Abs(distance.Y) < SystemParameters.MinimumVerticalDragDistance)
            return;

        // Releasing the button's capture cancels its click, so a drag never adds a note.
        AddButton.ReleaseMouseCapture();
        DragMove();
    }
}
