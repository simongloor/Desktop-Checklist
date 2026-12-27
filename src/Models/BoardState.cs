namespace DesktopChecklist.Models;

/// <summary>Everything that is saved to disk.</summary>
public sealed record BoardState(double? AddNoteLeft, double? AddNoteTop, List<Note> Notes);
