---
title: Export options
description: "PDF, DWG, DWF and XLSX export options in the Transmittal wizard."
permalink: /revit-addin/export-options/
parent: Revit add-in
nav_order: 1
---

# Export options
{: .no_toc }

These are the options on the **Export Formats** page of the [wizard]({{ '/revit-addin/' | relative_url }}). Files are named with the [filename rule]({{ '/settings/tags/' | relative_url }}) and saved to the output location from [Settings]({{ '/settings/' | relative_url }}).

1. TOC
{:toc}

## PDF

| Revit version | How PDFs are made |
|:---|:---|
| 2022 and later | Revit's PDF exporter by default. You can switch to the PDF24 printer if it is installed |
| 2021 | The PDF24 printer, which must be installed |

Options:

- View links in blue
- Hide reference and work planes
- Hide unreferenced view tags (on by default)
- Hide crop boundaries
- Hide scope boxes
- Replace halftone with thin lines
- Region edges mask coincident lines
- Use raster processing
- Raster quality and colours

## DWG

| Option | Notes |
|:---|:---|
| Use shared co-ordinates | Also writes a DWG for each view on the sheet, as well as the sheet itself |
| Hide unreferenced view tags | |
| Hide scope boxes | |
| Merge views on a sheet into single bound DWG | |
| Layer mapping | Pick a standard mapping or one set up in the model, or select **Load settings from file....** to use a `.txt` mapping file. Your choice is saved in the model |
| DWG version | |

The starting values come from the model's DWG export setup.

## DWF

- Export element properties
- Export areas and rooms
- View links in blue
- Hide reference and work planes, unreferenced view tags, crop boundaries and scope boxes
- Image quality, raster quality and colours

## XLSX

**Export Schedules on Sheets to XLSX** exports the schedules placed on each selected sheet as Excel workbooks.
The export excludes titleblock revision schedules.
Split instances of the same schedule are written once.

The workbook name combines the schedule name with the sheet filename.
For example, a schedule named `Door Schedule` on a sheet named `A101_Ground Floor` is saved as `A101_Ground Floor_Door Schedule.xlsx`.
Invalid filename characters in schedule names are removed.
XLSX files use the `<Format>` folder and filename rules configured in [Settings]({{ '/settings/' | relative_url }}).
