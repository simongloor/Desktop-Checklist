# Desktop-Checklist

A lightweight Windows program that puts checklists on your desktop as sticky notes.

## Scope

### General
- Starts automatically with Windows.
- Shows a small sticky note with a **+** on the desktop. Clicking it creates a new sticky note.
- All sticky notes, including the **+** note, can be moved around.
- Sticky notes are saved whenever they change and restored on restart.

### Sticky notes
- Each sticky note has a title and a body.
- The body consists of lists whose items can be checked.
- A reset icon at the top right unchecks all items on that sticky note.

## Architecture Goals

- Lightweight.
- Functionality lives within cleanly named folders and files.
