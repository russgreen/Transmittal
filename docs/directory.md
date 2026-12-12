---
title: Project directory
description: "Manage the companies and people who receive transmittals."
permalink: /directory/
nav_order: 5
---

# Project directory
{: .no_toc }

The directory holds the companies and people on a project. It lives in the project database, and you can open it from the Revit ribbon or the desktop app.

1. TOC
{:toc}

## Add and edit

{% include screenshot.html name="DirectoryViewPeople" alt="The People tab of the project directory" %}

The window has a **People** tab and a **Companies** tab. Add a company first, then its people.

- Click a cell to edit it. Press <kbd>Esc</kbd> to cancel the change, or <kbd>Tab</kbd> to move on.
- To add a record, use the **Click here to add a new...** row. Fill in the cells, then press <kbd>Enter</kbd> to finish.
- If a new person or company looks like one you already have, Transmittal asks whether to use the existing record.

{% include screenshot.html name="DirectoryViewCompanies" alt="The Companies tab of the project directory" fallback="https://user-images.githubusercontent.com/1886088/178133637-a494387d-e3c4-41b5-9056-610ef47e1c4d.png" %}

## Control who appears where

Each person has two tick boxes:

| Column | Effect |
|:---|:---|
| **Print in report** | Includes the person in the directory report |
| **Hide user from project distribution list** | Leaves the person out of the recipient list in the transmittal wizard. Useful for people who have left the project |

## Delete

You can delete a person only if no transmittals are recorded against them, and a company only if it has no people. To retire someone with a history, hide them instead.

## Reports and vCards

- **Directory report** lists the people marked **Print in report**. See [Reports]({{ '/settings/reports/' | relative_url }}).
- **History report** shows a transmittal summary for the selected person.
- **vCard export** saves the selected person to `Documents\Transmittal\Contacts`, ready to open in Outlook.

## Import from another project

1. Select **Import Directory**.
2. Choose the other project's `.tdb` file.
3. Tick the companies and people to copy, or use **Select all**.
4. Select **Import**.

Records you already have are not ticked and are never duplicated.

{% include screenshot.html name="ImportDirectory" alt="The Import Directory window" %}
