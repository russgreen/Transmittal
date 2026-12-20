using Transmittal.Models;
using TUnit.Core;

namespace Transmittal.Revit.Tests;

public sealed class CommandImportSettingsTests
{
    [Test]
    public async Task TryDeserializeSettings_ShouldRejectMalformedJson()
    {
        var result = ImportSettingsJsonValidator.TryDeserializeSettings(
            "{\"FileNameFilter\":\"<SheetNo>\"",
            out var settings,
            out var errorMessage);

        await Assert.That(result).IsFalse();
        await Assert.That(settings).IsNull();
        await Assert.That(errorMessage).IsEqualTo("The selected file is not valid JSON.");
    }

    [Test]
    public async Task TryDeserializeSettings_ShouldRejectNonObjectJson()
    {
        var result = ImportSettingsJsonValidator.TryDeserializeSettings(
            "[{\"FileNameFilter\":\"<SheetNo>\"}]",
            out var settings,
            out var errorMessage);

        await Assert.That(result).IsFalse();
        await Assert.That(settings).IsNull();
        await Assert.That(errorMessage).IsEqualTo("The selected file does not contain a Transmittal settings object.");
    }

    [Test]
    public async Task TryDeserializeSettings_ShouldRejectUnrecognizedJson()
    {
        var result = ImportSettingsJsonValidator.TryDeserializeSettings(
            "{\"OtherSetting\":true}",
            out var settings,
            out var errorMessage);

        await Assert.That(result).IsFalse();
        await Assert.That(settings).IsNull();
        await Assert.That(errorMessage).IsEqualTo("The selected file does not contain any recognized Transmittal settings.");
    }

    [Test]
    public async Task TryDeserializeSettings_ShouldRejectInvalidCollectionType()
    {
        var result = ImportSettingsJsonValidator.TryDeserializeSettings(
            "{\"IssueFormats\":false}",
            out var settings,
            out var errorMessage);

        await Assert.That(result).IsFalse();
        await Assert.That(settings).IsNull();
        await Assert.That(errorMessage).IsEqualTo("The selected file is not valid JSON.");
    }

    [Test]
    public async Task TryDeserializeSettings_ShouldAcceptRecognizedSettings()
    {
        var result = ImportSettingsJsonValidator.TryDeserializeSettings(
            """
            {
              "fileNameFilter": "<SheetNo>",
              "IssueFormats": [
                { "Code": "P", "Description": "Paper" }
              ],
              "DocumentStatuses": [
                { "Code": "S0", "Description": "PRELIMINARY WIP" }
              ]
            }
            """,
            out var settings,
            out var errorMessage);

        await Assert.That(result).IsTrue();
        await Assert.That(settings).IsNotNull();
        await Assert.That(settings!.FileNameFilter).IsEqualTo("<SheetNo>");
        await Assert.That(settings.IssueFormats).IsNotNull();
        await Assert.That(settings.DocumentStatuses).IsNotNull();
        await Assert.That(errorMessage).IsNull();
    }
}
