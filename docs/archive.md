---
title: Transmittal archive
description: "View, report on and correct recorded transmittals."
permalink: /archive/
nav_order: 6
---

# Transmittal archive
{: .no_toc }

The archive lists every transmittal recorded in the project database. Open it from the Revit ribbon or the desktop app.

1. TOC
{:toc}

## View a transmittal

Select a date in the **Transmittal Date** list. The **Documents / Sheets** tab shows what was issued, and the **Distribution** tab shows who received it.

{% include screenshot.html name="ArchiveView" alt="The transmittal archive" %}

## Toolbar

| Button | What it does |
|:---|:---|
| Reload | Reads the database again, to pick up other people's changes |
| Transmittal report | Opens the transmittal sheet for the selected transmittal |
| Summary report | Opens a summary of all transmittals |
| Summary between dates | Opens a summary limited to a date range |
| Master document list | Lists every document issued on the project |
| Merge | Combines the selected transmittals into one |
| Duplicate | Copies the selected transmittal, with its documents and recipients, to a new one dated today |
| Add package | Adds a package name to the list |

See [Reports]({{ '/settings/reports/' | relative_url }}) for file naming and templates.

## Correct a record

Turn on **Enable Editing** to change values, add documents or recipients, or remove them. Removing asks for confirmation and cannot be undone.

You can delete a whole transmittal only after removing all its documents and recipients.

## Merge transmittals

Merging is useful when you issue from several Revit models on the same day.

1. Select two or more transmittals with the same date.
2. Select **Merge** and confirm.

{: .warning }
Merging cannot be undone.

{% include screenshot.html name="ArchiveMerge" alt="Merging two transmittals" fallback="https://user-images.githubusercontent.com/1886088/178135252-0847442a-d1e3-41b9-a11f-ae7955d880d1.png" %}
