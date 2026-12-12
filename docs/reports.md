---
title: Reports
description: "The four reports, how they are named, and how to use your own templates."
permalink: /settings/reports/
redirect_from:
  - /reports/
nav_order: 8
---

# Reports
{: .no_toc }

1. TOC
{:toc}

## The four reports

| Report | Contents | Saved to |
|:---|:---|:---|
| Transmittal sheet | One transmittal: its documents and recipients | Issue sheet store |
| Transmittal summary | Documents against transmittal dates. All, between dates, or for one person | Issue sheet store |
| Master documents list | Every document issued | Issue sheet store |
| Project directory | People and companies | Directory store |

The folders are set in [Settings]({{ '/settings/' | relative_url }}#database--reports).

Sample output: [transmittal sheet](https://github.com/russgreen/Transmittal/blob/main/SampleReports/Alternative%20Sample%201/TransmittalSheet.pdf){:target="_blank" rel="noopener"}, [transmittal summary](https://github.com/russgreen/Transmittal/blob/main/SampleReports/Alternative%20Sample%201/TransmittalSummary.pdf){:target="_blank" rel="noopener"}, [project directory](https://github.com/russgreen/Transmittal/blob/main/SampleReports/Alternative%20Sample%201/ProjectDirectory.pdf){:target="_blank" rel="noopener"}.

## File names and numbers

Report files are named with your [filename rule]({{ '/settings/tags/' | relative_url }}), using the volume, level, type code and number from the report filename settings in place of the sheet values.

| Report | Number used |
|:---|:---|
| Transmittal sheet | The configured number plus the transmittal's ID |
| Summary for one person | The configured number plus the person's ID |
| Full or date-range summary, master documents list, directory | The configured number, unchanged |

## Built-in and custom templates

Reports work without any setup. To change their layout or branding:

1. Copy the templates you want to change into a shared folder.
2. Set that folder as **Report templates** in [Settings]({{ '/settings/' | relative_url }}).
3. Edit the copies.

Starting points are installed in `C:\Program Files\Transmittal\Report Templates`, and there are more examples in [SampleReports on GitHub](https://github.com/russgreen/Transmittal/tree/main/SampleReports){:target="_blank" rel="noopener"}.

You can use two kinds of template. For each report, Transmittal uses the first one it finds:

| Order | File in the report templates folder | Result |
|:---|:---|:---|
| 1 | `.xlsx` | An [Excel report]({{ '/settings/reports/excel/' | relative_url }}), saved and opened in Excel |
| 2 | `.rdlc` | Your [RDLC layout]({{ '/settings/reports/rdlc/' | relative_url }}) in the report viewer |
| 3 | Neither | The built-in report in the report viewer |

The file names must be exactly `TransmittalSheet`, `TransmittalSummary`, `MasterDocumentsList` or `ProjectDirectory`, with the `.xlsx` or `.rdlc` extension. You can mix the two kinds across reports.

{: .note }
To keep using the report viewer for a report, make sure there is no `.xlsx` file for it in the folder.
