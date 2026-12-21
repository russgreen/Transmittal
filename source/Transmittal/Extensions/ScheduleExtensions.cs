namespace Transmittal.Extensions;

internal static class ScheduleExtensions
{
    private static readonly char[] _illegalCharacters = { '<', '>', ':', '/', '\\', '*', '?', '"', '|' };

    /// <summary>
    /// Builds the file name, without extension, of a schedule exported from a sheet.
    /// </summary>
    /// <param name="scheduleName">Name of the schedule on the sheet.</param>
    /// <param name="sheetFileName">File name of the sheet the schedule is placed on.</param>
    public static string ToScheduleFileName(this string scheduleName, string sheetFileName)
    {
        return $"{sheetFileName}_{string.Concat(scheduleName.Split(_illegalCharacters))}";
    }
}
