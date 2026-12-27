using System.IO;
using System.Text.Json;
using DesktopChecklist.Models;

namespace DesktopChecklist.Services;

/// <summary>Loads and saves the board as a single JSON file.</summary>
public sealed class NoteStorage(string folder)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    private readonly string _file = Path.Combine(folder, "notes.json");

    public BoardState Load()
    {
        var empty = new BoardState(null, null, []);
        if (!File.Exists(_file))
            return empty;

        try
        {
            return JsonSerializer.Deserialize<BoardState>(File.ReadAllText(_file), Options) ?? empty;
        }
        catch (JsonException)
        {
            // Keep the unreadable file so its contents can still be recovered by hand.
            File.Move(_file, Path.Combine(folder, $"notes.unreadable-{DateTime.Now:yyyyMMdd-HHmmss}.json"), true);
            return empty;
        }
    }

    public void Save(BoardState state)
    {
        Directory.CreateDirectory(folder);

        // Write to a second file first, so a crash cannot leave a half-written one.
        var temporaryFile = _file + ".tmp";
        File.WriteAllText(temporaryFile, JsonSerializer.Serialize(state, Options));
        File.Move(temporaryFile, _file, true);
    }
}
