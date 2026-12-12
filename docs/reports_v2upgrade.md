---
title: Upgrade old report templates
description: "Add the package field to RDLC templates made before version 2."
permalink: /settings/reports_v2upgrade/
nav_exclude: true
---

# Upgrade old report templates
{: .no_toc }

Reports can group or sort documents by work package using the `DrgPackage` field. [RDLC templates]({{ '/settings/reports/rdlc/' | relative_url }}) made before version 2 of Transmittal do not declare it. To add it:

1. Open the template in a text editor, such as Notepad or [VS Code](https://code.visualstudio.com/).
2. Find the `<DataSets>` element. In `TransmittalSummary.rdlc`, find `<DataSet Name="dsSummaryItems">`. In `TransmittalSheet.rdlc`, find `<DataSet Name="dsTransmittalItems">`.
3. Add this field after `DrgStatus`:

   ```xml
   <Field Name="DrgPackage">
       <DataField>DrgPackage</DataField>
       <rd:TypeName>System.String</rd:TypeName>
   </Field>
   ```

   ![The new field in the XML](https://github.com/russgreen/Transmittal/assets/1886088/1ea084c8-a57a-423c-9f67-40cce6ef3c58)

4. Use `DrgPackage` in the report. For example, add it as a row group to sort drawings by package on the summary report.

   ![A row group using DrgPackage](https://github.com/russgreen/Transmittal/assets/1886088/e8a5562c-586a-4b0a-96a7-b34722c51bfb)
