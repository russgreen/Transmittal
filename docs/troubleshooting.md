---
title: Troubleshooting
description: "Common problems, log files and how to report a bug."
permalink: /troubleshooting/
nav_order: 10
---

# Troubleshooting
{: .no_toc }

1. TOC
{:toc}

## The installer says .NET 10 is required

Install the [.NET 10 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0), then run the installer again. It is needed even if your Revit version uses an older .NET.

## The ribbon panel is greyed out

You are in a family document. Switch to a project.

## The Transmittal button opens Settings

The model is not set up, or its database or CDE folder cannot be found. Check the paths in [Settings]({{ '/settings/' | relative_url }}), including that any network drive is connected.

## Save Settings is disabled

A required value is missing or invalid. Check for an empty box, a database or CDE folder that cannot be found, and an issue format or status without a unique code.

In the desktop app, settings are also read-only when the database was set up from Revit.

## Next or Finish is disabled in the wizard

| Page | Check |
|:---|:---|
| Drawing Sheets | At least one sheet is selected. With the ISO 19650 check on, volume, level, type, revision and status are filled in |
| Export Formats | At least one format is ticked |
| Distribution | If **Record issue** is ticked, the distribution has at least one recipient |

## PDF export is unavailable on Revit 2021

Install [PDF24 Creator](https://www.pdf24.org/). Revit 2021 needs its printer.

## My Excel template is not used

- The file name must match [exactly]({{ '/settings/reports/' | relative_url }}#built-in-and-custom-templates).
- It must be in the folder set as **Report templates**.
- See [common issues with Excel templates]({{ '/settings/reports/excel/' | relative_url }}#common-issues-to-check).

## Files were not added to the transfer

Drag them from the list in the Transmittal Browser onto the web page. See [File transfer]({{ '/file-transfer/' | relative_url }}).

## Log files

Logs are in `C:\ProgramData\Transmittal` and kept for seven days. The Revit add-in's logs start `Transmittal_Revit_Log` and the desktop app's start `Transmittal_Log`.

## Report a problem

[Open an issue on GitHub](https://github.com/russgreen/Transmittal/issues). Include your Transmittal and Revit versions, the steps that lead to the problem and the relevant log. Remove project details from logs before you attach them.
