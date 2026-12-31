# Robocopia

[Italiano](README.it.md)

A graphical interface for Robocopy on Windows 11, in English, Italian, Spanish, French and German. Install it, or run it without installing: it is a single file, `Robocopia.exe`.

![Robocopia](docs/robocopia-en.png)

## Download

Pick one of the two files on the [releases page](https://github.com/mcbadluke/Robocopia/releases/latest). The program is the same.

- **`Robocopia-…-Setup.exe`** installs it in `C:\Program Files\Robocopia`, adds it to the Start menu and creates an uninstaller. It asks for administrator rights.
- **`Robocopia-….zip`** installs nothing and needs no administrator rights: extract everything and open `Robocopia.exe`.

The program is not signed, so Windows may show "Windows protected your PC" the first time. Choose *More info*, then *Run anyway*.

## How to use it

1. Choose or drop the source and destination. With **Copy the folder itself** on, `C:\Photos` copied to `D:\Backup` ends up in `D:\Backup\Photos`; with it off, the contents go directly into `D:\Backup`.
2. **Preview** shows what would happen without touching any file.
3. **Start copy** begins. You can cancel at any time: run the copy again to continue with the missing files, and a half-copied file is redone from scratch.
4. The final summary lists the files that failed, and why.

## Language

On first run Robocopia uses the Windows language, or English if it is not one of the five. Change it with the globe button at the bottom; the right-click entry changes too. Copy logs are written by Robocopy in the Windows language, and so is the text of less common Windows errors.

## Default options

| Option | Meaning |
|---|---|
| `/E` | includes subfolders, even empty ones |
| `/XJ` | skips junctions and symbolic links |
| `/R:2 /W:2` | after an error, retries twice, waiting 2 seconds |
| `/XF Thumbs.db desktop.ini` | excludes Windows housekeeping files (can be turned off) |

You can change these in the window. The other switches add: `/XO /FFT` (only newer files), `/MOV` (move), `/MT:8 /NP` (8 files at a time), `/XD` and `/XF` (exclusions). **More options** shows the resulting command. File contents, attributes and dates are copied, **not access permissions**.

## Safeguards

- **Nothing is ever deleted from the destination.** The Robocopy options that do so (`/MIR` and `/PURGE`) are not available, and are rejected even if typed into the text fields.
- **Files are deleted from the source only if you choose "Move instead of copy"**, and only once copied. You have to turn it on and confirm it every time. Folders stay in the source, even if empty.
- If the destination has files newer than the originals, it tells you before overwriting them and offers to keep them.
- If a file is in use it retries, even with the versions of Robocopy that, due to a bug, would report it as "not found" and give up.
- It refuses a destination that is the source itself or is inside it.
- The PC shuts down only if the copy finishes without errors, after 60 seconds in which you can cancel.

## Right-click menu

Add or remove it under **More options**. It appears on folders, drives and folder backgrounds, for the current user only. In Windows 11 it is under **Show more options** (Shift+F10).

## Uninstall

- **Installed:** *Settings → Apps → Installed apps → Robocopia → Uninstall*. This also removes the right-click entry.
- **From the zip:** remove the right-click entry under **More options**, then delete `Robocopia.exe`.

Either way, settings and the last 30 logs stay in `%LOCALAPPDATA%\Robocopia`: you can delete that folder yourself.

## Translations

All texts are in `src/Robocopia/Motore/Testi.cs`, with the five languages side by side. Corrections are welcome. The source code is commented in Italian.

## Origin and license

Inspired by [CopyFolderTool](https://github.com/biteworks/CopyFolderTool) by biteworks (MIT license), from which it takes the idea and the options; the code has been rewritten. MIT license, see [LICENSE](LICENSE).

The included font is [Kode Mono](https://github.com/isaozler/kode-mono), under the [SIL Open Font License 1.1](src/Robocopia/Caratteri/LICENZA-KodeMono.txt).
