---
title: Tags in names
description: "The tags available in file and folder naming rules."
permalink: /settings/tags/
parent: Settings
nav_order: 1
---

# Tags in file and folder names
{: .no_toc }

A naming rule is ordinary text with tags that are replaced when files are exported. For example:

```
<ProjNo>-<Originator>-<Volume>-<Level>-<Type>-<Role>-<SheetNo>-<SheetName>-<Status>-<Rev>
```

That is the default filename rule. The default CDE rule is the same without `<Status>` and `<Rev>`.

1. TOC
{:toc}

## How tags behave

- Tags are case sensitive.
- If a tag has no value, it is removed along with the `-`, `_`, space or `\` that follows it.
- In file names, characters Windows does not allow become spaces, `:` becomes `-`, apostrophes are removed, and trailing punctuation is trimmed.
- Date tags use the date of the export.

## File name tags

| Tag | Replaced with |
|:---|:---|
| `<ProjNo>` | Revit project number |
| `<ProjId>` | Project identifier parameter (Project Information). Empty if you have not set one |
| `<ProjName>` | Revit project name |
| `<Originator>` | Originator parameter (Project Information) |
| `<Role>` | Role parameter (Project Information) |
| `<Volume>` | Volume parameter (sheet) |
| `<Level>` | Level parameter (sheet) |
| `<Type>` | Document type parameter (sheet) |
| `<SheetNo>` | Sheet number |
| `<SheetName>` | Sheet name in PascalCase, with spaces removed |
| `<SheetName2>` | Sheet name unchanged |
| `<Status>` | Status code parameter (sheet) |
| `<StatusDescription>` | Status description parameter (sheet) |
| `<Rev>` | Current revision of the sheet |
| `<Ext>` | File extension in upper case, for when the type must appear in the name |
| `<DateYY>`, `<DateYYYY>` | Two- or four-digit year |
| `<DateMM>` | Two-digit month |
| `<DateDD>` | Two-digit day |

## Folder tags

| Tag | Replaced with |
|:---|:---|
| `<Format>` | Export format: `PDF`, `DWG`, `DWF` or `XLSX` |
| `<Package>` | Package parameter (sheet) |
| `<SheetCollection>` | Sheet collection name (Revit 2025 and later) |
| `<DateYY>`, `<DateYYYY>`, `<DateMM>`, `<DateDD>` | As above |
| `%UserProfile%` | Your user folder, such as `C:\Users\name` |
| `%OneDriveConsumer%` | Your personal OneDrive folder |
| `%OneDriveCommercial%` | Your work OneDrive folder |

{: .note }
The tag list in the desktop app's settings does not offer `<Ext>`, `<Package>` or `<SheetCollection>`.
