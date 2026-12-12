---
title: Settings
description: "File naming, output folders, ISO 19650 checks, database, reports and shared parameters."
permalink: /settings/
nav_order: 9
---

# Settings
{: .no_toc }

Settings are stored in each Revit model. If a project has several models, configure each one. When a model uses a project database, saving also copies the settings to the database so the desktop app can use them.

**Save Settings** stays disabled while a required value is missing or invalid.

1. TOC
{:toc}

## Project Settings

{% include screenshot.html name="SettingsProject" alt="The Project Settings tab" %}

### Filename filter/rule

The rule used to name exported sheet files, built from [tags]({{ '/settings/tags/' | relative_url }}). Leave out the file extension.

### Output location

The folder for exported files. It can include date, format, package and sheet collection [tags]({{ '/settings/tags/' | relative_url }}). A preview of the resulting path appears under the box.

### Date format string

The format of the date written to sheets. The default is `dd.MM.yy`.

### Enforce ISO19650 parameter values

Requires every sheet being exported to have a volume, level, type, revision and status. Missing values are flagged, and the wizard will not continue until they are filled.

{% include screenshot.html name="ISO19650Warnings" alt="Sheets with missing values flagged" fallback="https://user-images.githubusercontent.com/1886088/173241746-1d1680d3-8e0b-4662-9726-86dbd51569e9.png" %}

### CDE copies

Tick **Create copies for CDE** to make a second set of files named to your common data environment's rules, using the **CDE Filename filter/rule**.

By default the copies go to a `CDE` folder under the output location, with an `ImportData.xlsx` file listing them. If the output location contains `<Format>`, `CDE` takes its place:

| Output location | CDE copies go to |
|:---|:---|
| `P:\Output\<Format>\<DateYY><DateMM><DateDD>` | `P:\Output\CDE\220702` |
| `P:\Output\<Format>\<Package>\<DateYY><DateMM><DateDD>` | `P:\Output\CDE\220702` |
| `P:\Output` | `P:\Output\CDE` |
| `P:\Output\<DateYY><DateMM><DateDD>` | `P:\Output\220702\CDE` |

To send them somewhere else, tick **Create copies to CDE output location below** and set the **CDE Output location**. No `ImportData.xlsx` is written in this case.

### File transfer

**Use file transfer service** and **File transfer service** control the [draft upload]({{ '/file-transfer/' | relative_url }}) feature.

### Issue formats and document statuses

**Issue formats** are the ways you send documents. The defaults are `P` Paper, `C` Cloud and `E` Email.

**Document statuses** are the codes you can set on sheets, such as `S2` For information. Edit both lists to match your project. Codes must be unique, and each list needs at least one entry.

## Database / Reports

{% include screenshot.html name="SettingsDatabase" alt="The Database / Reports tab" %}

| Setting | Purpose |
|:---|:---|
| **Use Project Database** | Records transmittals and enables reports |
| **Load settings from database** | Replaces the settings on screen with those saved in the database |
| **Project database** | The `.tdb` file. Use one per project, shared by all its models. See [Project database]({{ '/settings/databaseupdate/' | relative_url }}) |
| **Report templates** | Folder holding [custom report templates]({{ '/settings/reports/' | relative_url }}). Leave empty to use the built-in reports |
| **Issue sheet store** | Where transmittal sheets, summaries and master document lists are saved |
| **Directory store** | Where directory reports are saved |

### Report filename settings

For each of the four reports, set the **Volume / Functional**, **Level / Spatial**, **Type Code** and **Number** used to build its file name. [Reports]({{ '/settings/reports/' | relative_url }}#file-names-and-numbers) explains how the number is applied.

## Shared Parameters

{% include screenshot.html name="SettingsParameters" alt="The Shared Parameters tab" %}

### Add the standard parameters

**Add Standard Transmittal Parameters to Project** adds the parameters below. Adding them to your Revit template saves repeating this on each project.

| Category | Parameters |
|:---|:---|
| Project Information | Project Identifier, Originator, Role |
| Sheets | Volume, Level, Document Type, Status Code, Status Description, Package |

The definitions come from `Resources\TransmittalParameters.txt` in the add-in folder, for example `C:\ProgramData\Autodesk\Revit\Addins\2025\Transmittal`. For Revit 2027 and later the add-in folder is under `C:\Program Files\Autodesk\Revit\Addins`.

### Use your own parameters

If you already have equivalent shared parameters, tick **Use your own custom shared parameters** and enter their GUIDs, or pick each one with its **...** button. This also disables the add button.

## Desktop app settings

The desktop app's settings cover the project details (number, name, client, originator and role), filename rule, output location, date format, ISO 19650 check, issue formats, document statuses and the three report folders.

If the database was set up from Revit, these are read-only in the desktop app. Change them in Revit.

## Import settings from a file

**Import Settings** on the ribbon loads a `.json` file into the settings window. Check each tab, then select **Save Settings**. The database path is not imported, so choose it afterwards.

To make your own file, start from `C:\Program Files\Transmittal\Resources\ImportTemplate.json`. The supplied file does not include `SheetPackageParamGuid`. If you use the standard parameters, add:

```json
"SheetPackageParamGuid": "24308d83-9bd6-42cb-a801-d253b37dde03"
```

## Files Transmittal creates

| What | Where |
|:---|:---|
| Exported files, issue sheets and directory reports, by default | `Documents\Transmittal` |
| Recent databases and file transfer data | `%LocalAppData%\Transmittal` |
| Log files, kept for seven days | `C:\ProgramData\Transmittal` |
