using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text.Json;
using Transmittal.Library.Models;

namespace Transmittal.Models;

internal static class ImportSettingsJsonValidator
{
    public static bool TryReadAndDeserializeSettings(
        string jsonFilePath,
        [NotNullWhen(true)] out ImportSettingsModel? settings,
        [NotNullWhen(false)] out string? errorMessage)
    {
        settings = null;
        errorMessage = null;

        string jsonString;
        try
        {
            jsonString = File.ReadAllText(jsonFilePath);
        }
        catch (IOException exception)
        {
            errorMessage = $"The settings file could not be read. {exception.Message}";
            return false;
        }
        catch (UnauthorizedAccessException exception)
        {
            errorMessage = $"The settings file could not be read. {exception.Message}";
            return false;
        }

        return TryDeserializeSettings(jsonString, out settings, out errorMessage);
    }

    public static bool TryDeserializeSettings(
        string jsonString,
        [NotNullWhen(true)] out ImportSettingsModel? settings,
        [NotNullWhen(false)] out string? errorMessage)
    {
        settings = null;
        errorMessage = null;

        if (string.IsNullOrWhiteSpace(jsonString))
        {
            errorMessage = "The selected file is empty.";
            return false;
        }

        try
        {
            using var jsonDocument = JsonDocument.Parse(jsonString);
            if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
            {
                errorMessage = "The selected file does not contain a Transmittal settings object.";
                return false;
            }

            var recognizedPropertyFound = false;
            foreach (var property in jsonDocument.RootElement.EnumerateObject())
            {
                if (IsRecognizedSettingsProperty(property.Name))
                {
                    recognizedPropertyFound = true;
                    break;
                }
            }

            if (!recognizedPropertyFound)
            {
                errorMessage = "The selected file does not contain any recognized Transmittal settings.";
                return false;
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            settings = JsonSerializer.Deserialize<ImportSettingsModel>(jsonString, options);
            if (settings is null)
            {
                errorMessage = "The selected file could not be converted to Transmittal settings.";
                return false;
            }

            if (settings.IssueFormats is null)
            {
                errorMessage = "The selected file contains an invalid IssueFormats setting.";
                return false;
            }

            if (settings.DocumentStatuses is null)
            {
                errorMessage = "The selected file contains an invalid DocumentStatuses setting.";
                return false;
            }

            return true;
        }
        catch (JsonException)
        {
            errorMessage = "The selected file is not valid JSON.";
            return false;
        }
        catch (NotSupportedException)
        {
            errorMessage = "The selected file contains settings with unsupported JSON values.";
            return false;
        }
    }

    private static bool IsRecognizedSettingsProperty(string propertyName)
    {
        return propertyName.Equals(nameof(SettingsModel.FileNameFilter), StringComparison.OrdinalIgnoreCase)
            || propertyName.Equals(nameof(SettingsModel.DrawingIssueStore), StringComparison.OrdinalIgnoreCase)
            || propertyName.Equals(nameof(SettingsModel.DateFormatString), StringComparison.OrdinalIgnoreCase)
            || propertyName.Equals(nameof(SettingsModel.IssueFormats), StringComparison.OrdinalIgnoreCase)
            || propertyName.Equals(nameof(SettingsModel.DocumentStatuses), StringComparison.OrdinalIgnoreCase)
            || propertyName.Equals(nameof(SettingsModel.ProjectIdentifier), StringComparison.OrdinalIgnoreCase)
            || propertyName.Equals(nameof(SettingsModel.ProjectName), StringComparison.OrdinalIgnoreCase)
            || propertyName.Equals(nameof(SettingsModel.RecordTransmittals), StringComparison.OrdinalIgnoreCase);
    }
}
