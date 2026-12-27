# Desktop-Checklist

A lightweight Windows program that puts checklists on your desktop as sticky notes.

## Scope

### General
- Starts automatically with Windows.
- Shows a small sticky note with a **+** on the desktop. Clicking it creates a new sticky note.
- All sticky notes, including the **+** note, can be moved around.
- Sticky notes stay on the desktop, behind other windows.
- Sticky notes are saved whenever they change and restored on restart.

### Sticky notes
- Each sticky note has a title and a body.
- The body consists of lists whose items can be checked.
- A sticky note turns grey when all its items are checked.
- A reset icon at the top right unchecks all items on that sticky note.

## Architecture Goals

- Lightweight.
- Functionality lives within cleanly named folders and files.

## Usage

- **Add a note:** click the **+** note. **Move a note:** drag the bar at its top. The **+** note can be dragged directly.
- **Items:** Enter adds an item below, Backspace in an empty item removes it.
- **Delete a note:** click the bin icon, then "Delete?".
- **Exit:** right-click the **+** note.
- **Turn off starting with Windows:** use "Startup apps" in Task Manager.

Notes are stored in `%AppData%\Desktop-Checklist\notes.json`.

## Development

Requires the .NET 9 SDK or later. The app is built with C# and WPF.

```
dotnet run --project src
dotnet publish src -c Release -o publish
```

- `dotnet run` starts a debug build, which keeps separate data and does not start with Windows.
- `publish\DesktopChecklist.exe` is the real app. It registers itself to start with Windows from the folder it is run from, so put it in its final location first.
