# Changelog

## 0.6.0

- Add an opt-in **Start at login** toggle to the Windows tray menu.

## 0.5.0

- Hide individual entries from list previews and content search without affecting recall.
- On Windows, Alt+Enter pastes plain text and deletes the entry after Windows accepts the
  paste keystrokes. The entry is kept if automatic paste is unavailable.
- Upgrade existing history in place; Dito 0.4.0 and older cannot read the upgraded database.

## 0.4.0

- Import Unicode text history from a Ditto database backup with the Windows
  `--import-from-ditto` command, with an optional dry run.
- Trim surrounding whitespace from new clipboard captures and skip empty results.
  Existing history is unchanged. On Windows, trimmed clips are saved as plain text only.
- Replace the local Windows build after publishing to a fresh directory, so an
  update cannot leave incompatible DLLs behind.

## 0.3.0

- Delete the selected history entry immediately with Delete or **Delete entry**.
- Give an entry an optional label and find it by that label using regular search.
- Do not offer an empty Older page when results end on a full page.
- Existing history is upgraded in place. Dito 0.2.0 and older cannot read the
  upgraded database.

## 0.2.0

- Add `Dito.Gnome`, a GNOME Shell 50 extension for Wayland clipboard capture and
  a searchable history popup. Enable the extension without launching another app.
- Add `Dito.X11` (previously named `Dito.Linux` in development), an Avalonia app
  for native X11 with text capture, searchable history, and manual paste.
- Split the shared history code from the Windows and Linux frontends. Releases
  include Linux x64 and Arm64 archives alongside the existing Windows ZIPs.

## 0.1.0

- Windows 11 tray app with pausable capture and persistent, deduplicated local history.
- Ctrl+backtick opens full-text search, with keyboard navigation and a plain-text preview.
- Enter pastes plain text; Shift+Enter preserves saved HTML/RTF when supported;
  Ctrl+Enter copies without pasting.
