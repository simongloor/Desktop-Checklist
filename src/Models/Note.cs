namespace DesktopChecklist.Models;

public sealed record Note(string Title, double Left, double Top, List<ChecklistItem> Items);
