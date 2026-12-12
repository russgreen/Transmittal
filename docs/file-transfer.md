---
title: File transfer
description: "Prepare a draft WeTransfer or Smash upload of the files in a transmittal."
permalink: /file-transfer/
nav_order: 7
---

# File transfer
{: .no_toc }

{: .note }
File transfer is a preview feature. It depends on the layout of the transfer websites, so it can stop working when they change.

Transmittal can open [WeTransfer](https://wetransfer.com/) or [Smash](https://fromsmash.com/) and load your exported files into a new upload. **It does not send anything.** You check the upload, add the recipients and send it yourself. The recipients' email addresses are on your clipboard if you recorded the transmittal from Revit.

## Turn it on

In Revit, open **Settings**, tick **Use file transfer service** and choose the service. Then, on the **Distribution** page of the wizard, tick the draft upload box.

## What happens

1. When you finish the wizard, the Transmittal Browser window opens on the transfer site.
2. Transmittal accepts the site's cookie and terms prompts for you.
3. It adds your files to the upload.
4. You complete and send the transfer.

If the files are not added automatically, drag them from the file list in the Transmittal Browser onto the page. Double-click a file in that list to open it.

{% include screenshot.html name="TransmittalBrowser" alt="The Transmittal Browser with a draft upload" %}

## Requirements

The Microsoft Edge WebView2 Runtime must be installed.

## Set the service for everyone

An administrator can force the service on a computer with the registry string value `FileTransferService` under `HKEY_LOCAL_MACHINE\SOFTWARE\Transmittal`. Set it to `WeTransfer` or `Smash`.
