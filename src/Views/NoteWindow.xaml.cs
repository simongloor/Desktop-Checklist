using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using DesktopChecklist.Services;
using DesktopChecklist.ViewModels;

namespace DesktopChecklist.Views;

/// <summary>A sticky note with a title and a checklist.</summary>
public partial class NoteWindow : Window
{
    public const double NoteWidth = 260;

    private readonly NoteViewModel _note;
    private readonly DispatcherTimer _confirmDeleteTimer = new() { Interval = TimeSpan.FromSeconds(3) };

    public NoteWindow(NoteViewModel note)
    {
        InitializeComponent();
        _note = note;
        DataContext = note;
        Width = NoteWidth;
        WindowPlacement.Place(this, note.Left, note.Top, NoteWidth, MinHeight);
        DesktopLayer.Attach(this);

        LocationChanged += (_, _) =>
        {
            _note.Left = Left;
            _note.Top = Top;
        };
        _confirmDeleteTimer.Tick += (_, _) => AskToConfirmDelete(false);
        Closed += (_, _) => _confirmDeleteTimer.Stop();
    }

    public event Action? DeleteRequested;

    public void FocusTitle() => TitleBox.Focus();

    private void OnDrag(object sender, MouseButtonEventArgs e) => DragMove();

    private void OnResetClick(object sender, RoutedEventArgs e) => _note.UncheckAll();

    private void OnAddItemClick(object sender, RoutedEventArgs e) => InsertItem(_note.Items.Count);

    private void OnRemoveItemClick(object sender, RoutedEventArgs e) => _note.Items.Remove(ItemOf(sender));

    private void OnTitleKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
            return;

        e.Handled = true;
        if (_note.Items.Count == 0)
            InsertItem(0);
        else
            FocusItem(_note.Items[0]);
    }

    /// <summary>Enter adds an item below, Backspace in an empty item removes it.</summary>
    private void OnItemKeyDown(object sender, KeyEventArgs e)
    {
        var item = ItemOf(sender);
        var index = _note.Items.IndexOf(item);

        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            InsertItem(index + 1);
        }
        else if (e.Key == Key.Back && item.Text.Length == 0)
        {
            e.Handled = true;
            _note.Items.RemoveAt(index);
            if (_note.Items.Count > 0)
                FocusItem(_note.Items[Math.Max(0, index - 1)]);
            else
                FocusTitle();
        }
    }

    private void OnDeleteClick(object sender, RoutedEventArgs e) => AskToConfirmDelete(true);

    private void OnConfirmDeleteClick(object sender, RoutedEventArgs e) => DeleteRequested?.Invoke();

    private void AskToConfirmDelete(bool ask)
    {
        _confirmDeleteTimer.IsEnabled = ask;
        DeleteButton.Visibility = ask ? Visibility.Collapsed : Visibility.Visible;
        ConfirmDeleteButton.Visibility = ask ? Visibility.Visible : Visibility.Collapsed;
    }

    private void InsertItem(int index) => FocusItem(_note.InsertItem(index));

    private void FocusItem(ChecklistItemViewModel item)
    {
        // A new item has no text box until layout has run.
        ItemList.UpdateLayout();
        if (ItemList.ItemContainerGenerator.ContainerFromItem(item) is ContentPresenter row
            && row.ContentTemplate.FindName("ItemText", row) is TextBox textBox)
        {
            textBox.Focus();
            textBox.CaretIndex = textBox.Text.Length;
        }
    }

    private static ChecklistItemViewModel ItemOf(object sender) =>
        (ChecklistItemViewModel)((FrameworkElement)sender).DataContext;
}
