using DesktopChecklist.Models;

namespace DesktopChecklist.ViewModels;

public sealed class ChecklistItemViewModel(ChecklistItem item) : ObservableObject
{
    private string _text = item.Text;
    private bool _isChecked = item.IsChecked;

    public string Text
    {
        get => _text;
        set => SetProperty(ref _text, value);
    }

    public bool IsChecked
    {
        get => _isChecked;
        set => SetProperty(ref _isChecked, value);
    }

    public ChecklistItem ToModel() => new(Text, IsChecked);
}
