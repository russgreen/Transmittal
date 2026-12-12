---
title: Project database
description: "How the project database is shared, upgraded and edited."
permalink: /settings/databaseupdate/
parent: Settings
nav_order: 2
---

# Project database
{: .no_toc }

The project database is a single [SQLite](https://www.sqlite.org/) file with the extension `.tdb`. It holds the project directory, issue formats, document statuses, project settings and every recorded transmittal.

1. TOC
{:toc}

## Sharing

Use one database per project and point every Revit model on the project to it. Several people can read it at once, but only one can write at a time.

If someone else is writing, Transmittal waits and tries again. If a save still fails, try again once they have finished.

## Upgrades

A database is upgraded automatically when a newer version of Transmittal opens it. Copy the file first if colleagues are still on an older version.

If you open a database made by a newer version, Transmittal asks you to check for updates. A read-only database cannot be upgraded, so remove the read-only setting and try again.

## Editing outside Transmittal

You can inspect or edit the file with [DB Browser for SQLite](https://sqlitebrowser.org/). Back it up first.

## Related files

If you use automatic [summary revisions]({{ '/settings/reports/excel/' | relative_url }}#automatic-summary-revision), a `<database name>.summaryrevision.json` file sits beside the database. Keep the two together.
