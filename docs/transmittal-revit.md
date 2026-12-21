---
title: Revit add-in
description: "The Transmittal ribbon and the wizard for revising, exporting and recording drawing sheets in Revit."
permalink: /revit-addin/
redirect_from:
  - /transmittal/
nav_order: 3
---

# Revit add-in
{: .no_toc }

1. TOC
{:toc}

## Ribbon

| Button | What it does |
|:---|:---|
| **Transmittal** | Opens the wizard described below |
| **Project Directory** | Opens the [project directory]({{ '/directory/' | relative_url }}). Needs a project database |
| **Transmittal Archive** | Opens the [archive]({{ '/archive/' | relative_url }}). Needs a project database |
| **Settings** | Opens the [settings]({{ '/settings/' | relative_url }}) for this model |
| **Import Settings** (under Settings) | Loads settings from a [`.json` file]({{ '/settings/' | relative_url }}#import-settings-from-a-file) |
| **About** (under Settings) | Shows the version and checks for updates |

The panel is disabled in family documents.

To rename the ribbon tab, create `C:\Program Files\Transmittal\ribbontab.txt` with the new name on the first line, then restart Revit.

## Open the wizard

Select **Transmittal**. Revit first asks whether to save the model, which is recommended before a long export. You can save and continue, continue without saving, or cancel.

If the model is not set up yet, or the database or CDE folder it points to cannot be found, **Settings** opens instead.

## 1. Drawing sheets

{% include screenshot.html name="TransmittalAddinPage1" alt="The Drawing Sheets page of the wizard" %}

Select the sheets to issue. You can sort and filter every column. On Revit 2025 and later, sheets are grouped by sheet collection.

You can edit **Name**, **Volume / Functional**, **Level / Spatial**, **Type**, **Package**, **Date**, **Dr** and **Ch** in the grid. Edits are written back to the sheets in the model straight away. To copy a value down several rows, hold **Alt** and drag.

If two sheets share a type and number, the wizard warns you and highlights them.

### Revise sheets

Select **Revise sheets** to apply a revision to the selected sheets. Pick an existing revision, or create one with its date, description, numbering, issued by and issued to.

{% include screenshot.html name="RevisionsDialog" alt="The revisions dialog" fallback="https://user-images.githubusercontent.com/1886088/176995586-5ae120ed-89dc-44fe-a017-f2e5b4b9082f.png" %}

### Set sheet status

Select **Sheet status** to set the status code and status description on the selected sheets.

{% include screenshot.html name="SheetStatusDialog" alt="The sheet status dialog" fallback="https://user-images.githubusercontent.com/1886088/176995607-054e6236-2352-420d-b5ff-0ec5cec5ce1b.png" %}

### Choose formats per sheet

By default every selected sheet is exported in all the formats you pick on the next page. To choose formats sheet by sheet, tick **Enable Per Sheet Export Formats**, then use the PDF, DWG, DWF and XLSX buttons to set the selected sheets. Transmittal remembers this option.

### ISO 19650 checks

If **Enforce ISO19650 parameter values** is on, **Next** stays disabled until every sheet to be exported has a volume, level, type, revision and status.

## 2. Export formats

Tick PDF, DWG, DWF, XLSX or any combination, and set the options for each. See [Export options]({{ '/revit-addin/export-options/' | relative_url }}).

**Export Schedules on Sheets to XLSX** exports each schedule placed on a selected sheet to a separate `.xlsx` workbook. Titleblock revision schedules are excluded. The schedule name and sheet filename identify the output file.

{% include screenshot.html name="ExportFormats" alt="The Export Formats page of the wizard" fallback="https://user-images.githubusercontent.com/1886088/176995613-9f557596-013f-4e5b-aa43-ec3ddf33f2fc.png" %}

## 3. Distribution

{% include screenshot.html name="Distribution" alt="The Distribution page of the wizard" fallback="https://user-images.githubusercontent.com/1886088/176995621-01552177-3b57-43a0-8ea6-3c79c19dfa90.png" %}

1. Select people in the directory list on the left. To add someone new, use the add button above the list.
2. Set the number of **Copies** and the **Issue format**.
3. Select **Add to distribution**.

| Option | Effect |
|:---|:---|
| **Record issue and generate issue sheet** | Records the transmittal in the database. Needs a database and at least one recipient. Untick it to export without recording, for example for an internal review |
| **Generate files for cloud** | Makes a second set of copies for your common data environment (CDE), named with the [CDE filename rule]({{ '/settings/' | relative_url }}#cde-copies) |
| **Create a draft upload** | Preview feature. See [File transfer]({{ '/file-transfer/' | relative_url }}) |

## Finish

Select **Finish**. If any output file already exists, choose one of:

- continue and overwrite the existing files
- continue and use the existing files without exporting them again
- go back and revise the selected sheets
- cancel

A progress window shows each sheet as it is exported. If you chose to record the issue, Transmittal then:

1. marks the revisions on the exported sheets as issued
2. records the transmittal in the database
3. opens the [transmittal sheet report]({{ '/settings/reports/' | relative_url }})
4. copies the recipients' email addresses to the clipboard

Finally, it opens the output folders. It does not open them when you use file transfer.

{% include screenshot.html name="TransmittalSheetReport" alt="A transmittal sheet in the report viewer" fallback="https://user-images.githubusercontent.com/1886088/176995644-b5646a98-d28b-421d-986b-6b92be854c6e.png" %}
