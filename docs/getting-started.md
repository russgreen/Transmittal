---
title: Getting started
description: "Requirements, installation, first project setup and your first transmittal."
permalink: /getting-started/
nav_order: 2
---

# Getting started
{: .no_toc }

1. TOC
{:toc}

## Requirements

| Requirement | Needed for |
|:---|:---|
| 64-bit Windows | Everything |
| [.NET 10 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0) | Everything. The installer stops if it is missing, whichever Revit version you use |
| Autodesk Revit 2021 to 2027 | The Revit add-in. The desktop app runs without Revit |
| [PDF24 Creator](https://www.pdf24.org/) | PDF export from Revit 2021. Optional on Revit 2022 and later |
| Microsoft Edge WebView2 Runtime | [File transfer]({{ '/file-transfer/' | relative_url }}) only |

## Install

1. Download `Transmittal.<version>.msi` from the [releases page](https://github.com/russgreen/Transmittal/releases).
2. Close Revit.
3. Run the installer. It installs for all users of the computer, so it needs administrator rights.

The installer adds:

- the desktop app in `C:\Program Files\Transmittal`, with a desktop shortcut
- the add-in for every supported Revit version
- the `.tdb` file association, so double-clicking a project database opens it

Installing over an older version upgrades it. You cannot install an older version over a newer one.

## Update

Open **About** from the Revit ribbon or the desktop app to check for, download and install updates. Updates are offered within your current major version. For a new major version, download it from the releases page.

## Set up a project

Settings are stored in each Revit model, so do this once per model. [Roll settings out to other models](#roll-settings-out-to-other-models) shortens the repeat work.

1. Open the model and select **Settings** on the Transmittal ribbon.
2. On the **Shared Parameters** tab, select **Add Standard Transmittal Parameters to Project**. If your template already has equivalent shared parameters, [map those instead]({{ '/settings/' | relative_url }}#shared-parameters).
3. On the **Project Settings** tab, set the [filename rule]({{ '/settings/tags/' | relative_url }}) and the output location.
4. On the **Database / Reports** tab, tick **Use Project Database** and choose an existing `.tdb` file or create a new one. A suggested name is `<ProjNo>-<Originator>-XX-XX-DB-<Role>-0001.tdb`.
5. Select **Save Settings**.
6. In Revit's **Project Information**, fill in the originator, role and, if you use one, the project identifier.
7. Select **Project Directory** on the ribbon and add the companies and people you issue to. See [Project directory]({{ '/directory/' | relative_url }}).

{: .note }
You can skip the database if you only want to export files. Without it, nothing is recorded and no transmittal sheet is produced.

## Send your first transmittal

1. Select **Transmittal** on the ribbon.
2. Select the sheets, then revise them or set their status.
3. Choose the export formats.
4. Add recipients to the distribution and select **Finish**.

Each step is described in [Revit add-in]({{ '/revit-addin/' | relative_url }}).

## Roll settings out to other models

Use either of these:

- **Load from the database.** In **Settings**, tick **Use Project Database**, choose the project's database, select **Load settings from database**, check the tabs and save.
- **Import a settings file.** Use [Import Settings]({{ '/settings/' | relative_url }}#import-settings-from-a-file) to apply a company standard from a `.json` file.

All models on a project should point to the same database.
