---
title: Desktop app
description: "Record and report transmittals of any document without Revit."
permalink: /standalone/
redirect_from:
  - /standalonetransmittal/
nav_order: 4
---

# Desktop app
{: .no_toc }

The desktop app works with the same [project database]({{ '/settings/databaseupdate/' | relative_url }}) as the Revit add-in, and can record transmittals of any document.

1. TOC
{:toc}

## Open a project

Double-click a `.tdb` file, or start **Transmittal** from the desktop shortcut and use the menu:

- **New tdb file...** creates a database and opens its settings. It does not overwrite an existing file.
- **Open tdb file...** opens an existing database.
- **Recent files** lists the databases you used last.

The main window shows the project number, project name and database. Its buttons open the transmittal wizard, [archive]({{ '/archive/' | relative_url }}), [directory]({{ '/directory/' | relative_url }}), [settings]({{ '/settings/' | relative_url }}#desktop-app-settings) and About.

{% include screenshot.html name="DesktopMain" alt="The desktop app main window" fallback="https://github.com/russgreen/Transmittal/assets/1886088/15125ada-2530-4fbf-9c48-6c10a59ec078" %}

## Record a transmittal

### 1. Add the documents

Drag files onto the grid, or add a row by hand. You can edit every value, and hold **Alt** and drag to copy a value down several rows. Use the add package button to add a package name to the list.

When a file name matches your [filename rule]({{ '/settings/tags/' | relative_url }}), its parts fill the columns. Anything that cannot be read gets a placeholder, which you should check:

| Column | Placeholder |
|:---|:---|
| Volume | `ZZ` |
| Level | `XX` |
| Type | `DR` |
| Number | `0000` |
| Name | `Title` |
| Status | `S0` |
| Revision | `P01` |

{% include screenshot.html name="DesktopDocuments" alt="The documents page of the desktop wizard" fallback="https://github.com/russgreen/Transmittal/assets/1886088/7be8b8dd-e4db-4f13-aa27-52df07d2b1ab" %}

### 2. Choose the recipients

Select people, set the copies and issue format, and select **Add to distribution**.

Two optional extras:

- **Zip documents** saves a zip of the files in your output location. It uses the fixed part of the path, before the first tag, and that folder must already exist.
- **Create a draft upload** prepares a [file transfer]({{ '/file-transfer/' | relative_url }}).

{% include screenshot.html name="DesktopDistribution" alt="The distribution page of the desktop wizard" fallback="https://github.com/russgreen/Transmittal/assets/1886088/7272d586-1e13-4408-aae0-dab9c045370e" %}

### 3. Finish

Select **Finish** to record the transmittal and open the transmittal sheet report.

## Command line

`Transmittal.Desktop.exe` accepts these arguments, which is useful for shortcuts:

| Argument | Opens |
|:---|:---|
| `--database=<path>` | The database at `<path>`. Combine it with one of the arguments below |
| `--directory` | The project directory |
| `--archive` | The transmittal archive |
| `--transmittal=<id>` | The transmittal sheet report for one transmittal |
| `--about` | The About window |

For example, `Transmittal.Desktop.exe --database=P:\1234\1234.tdb --archive`.
