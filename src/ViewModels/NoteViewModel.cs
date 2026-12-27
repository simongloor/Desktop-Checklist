using System.Collections.ObjectModel;
using DesktopChecklist.Models;

namespace DesktopChecklist.ViewModels;

public sealed class NoteViewModel : ObservableObject
{
    private string _title;
    private double _left;
    private double _top;

    public NoteViewModel(Note note)
    {
        _title = note.Title;
        _left = note.Left;
        _top = note.Top;

        foreach (var item in note.Items)
            Items.Add(Track(new ChecklistItemViewModel(item)));

        PropertyChanged += (_, _) => Changed?.Invoke();
        Items.CollectionChanged += (_, _) => Changed?.Invoke();
    }

    /// <summary>Raised when anything that needs saving has changed.</summary>
    public event Action? Changed;

    public ObservableCollection<ChecklistItemViewModel> Items { get; } = [];

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public double Left
    {
        get => _left;
        set => SetProperty(ref _left, value);
    }

    public double Top
    {
        get => _top;
        set => SetProperty(ref _top, value);
    }

    public ChecklistItemViewModel InsertItem(int index)
    {
        var item = Track(new ChecklistItemViewModel(new ChecklistItem("", false)));
        Items.Insert(index, item);
        return item;
    }

    public void UncheckAll()
    {
        foreach (var item in Items)
            item.IsChecked = false;
    }

    public Note ToModel() => new(Title, Left, Top, Items.Select(item => item.ToModel()).ToList());

    private ChecklistItemViewModel Track(ChecklistItemViewModel item)
    {
        item.PropertyChanged += (_, _) => Changed?.Invoke();
        return item;
    }
}
