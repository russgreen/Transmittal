using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Transmittal.Library.Extensions;

public static class NamingExtensions
{
    /// <summary>
    /// Parses out folder paths that contain an optional <Format>, <DateDD>, <DateMM>, <DateYY>, <DateYYYY>, <Package>, <SheetCollection> tags
    /// </summary>
    /// <param name="path">the path the the folder containing the <FORMAT> tag</param>
    /// <param name="format">the text to replace the <FORMAT>  tag with, e.g. PDF, DWG, etc</param>
    /// <returns></returns>
    public static string ParseFolderName(this string path, string format, string package = null, string sheetCollection = null)
    {
        path = path.ParsePathWithEnvironmentVariables();

        var replacements = new Dictionary<string, string>
        {
            { "<DateDD>", DateTime.Now.ToStringDD() },
            { "<DateMM>", DateTime.Now.ToStringMM() },
            { "<DateYY>", DateTime.Now.ToStringYY() },
            { "<DateYYYY>", DateTime.Now.Year.ToString() },
            { "<Format>", format },
            { "<Package>", package },
            { "<SheetCollection>", sheetCollection }
        };

        foreach (var replacement in replacements)
        {
            if (string.IsNullOrEmpty(replacement.Value))
            {
                if (path.Contains(replacement.Key))
                {
                    path = RemoveTrailingSeparator(path, replacement.Key);
                    path = path.Replace(replacement.Key, string.Empty);
                }
            }

            if (!string.IsNullOrEmpty(replacement.Value))
            {
                path = path.Replace(replacement.Key, replacement.Value);
            }
        }

        return path;
    }

    /// <summary>
    /// Parses out folder paths replacing <> tags and calls ParsePathWithEnvironmentVariables()
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    public static string ParseFolderName(this string path)
    {
        path = path.ParsePathWithEnvironmentVariables();

        //only keep the text up to the first < character
        int index = path.IndexOf('<');
        if (index >= 0)
        {
            path = path.Substring(0, index);
        }

        return path;
    }


    /// <summary>
    /// Parses out folder paths that contain optional environment variables tags, %UserProfile%, %OneDriveConsumer%, %OneDriveCommercial%
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    public static string ParsePathWithEnvironmentVariables(this string path)
    {
        path = path.Replace("%UserProfile%", Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));

        path = path.Replace("%OneDriveConsumer%", Environment.GetEnvironmentVariable("OneDriveConsumer"));
        path = path.Replace("%OneDriveCommercial%", Environment.GetEnvironmentVariable("OneDriveCommercial"));

        return path;
    }

    /// <summary>
    /// Parses out file names that contain optional tags
    /// </summary>
    /// <param name="filenameFilter"></param>
    /// <param name="projNo"></param>
    /// <param name="projId"></param>
    /// <param name="projName"></param>
    /// <param name="originator"></param>
    /// <param name="volume"></param>
    /// <param name="level"></param>
    /// <param name="type"></param>
    /// <param name="role"></param>
    /// <param name="sheetNo"></param>
    /// <param name="sheetName"></param>
    /// <param name="rev"></param>
    /// <param name="status"></param>
    /// <param name="status2">The status description</param>
    /// <returns></returns>
    public static string ParseFilename(this string filenameFilter, string projNo, string projId, string projName, string originator, 
       string volume, string level, string type, string role, string sheetNo, string sheetName, string rev, string status, string statusDescription, string ext = null)
     {
        string fileName = filenameFilter;
        var now = DateTime.Now;
       var normalizedExt = string.IsNullOrWhiteSpace(ext)
           ? null
           : ext.Trim().TrimStart('.').ToUpperInvariant();

       var replacements = new Dictionary<string, string>
       {
           { "<Originator>", originator },
           { "<Volume>", volume },
           { "<Level>", level },
           { "<Type>", type },
           { "<Role>", role },
           { "<ProjId>", projId },
           { "<ProjNo>", projNo },
           { "<ProjName>", projName },
           { "<SheetNo>", sheetNo },
           { "<SheetName>", sheetName.ToCompactName() },
           { "<SheetName2>", sheetName },
           { "<Rev>", rev },
           { "<Status>", status },
           { "<StatusDescription>", statusDescription },
           { "<Ext>", normalizedExt },
           { "<DateDD>", now.ToStringDD() },
           { "<DateMM>", now.ToStringMM() },
           { "<DateYY>", now.ToStringYY() },
           { "<DateYYYY>", now.Year.ToString() }
       };

        foreach (var replacement in replacements)
        {
            if (string.IsNullOrEmpty(replacement.Value))
            {
                if (fileName.Contains(replacement.Key))
                {

                    fileName = RemoveTrailingSeparator(fileName, replacement.Key);
                    fileName = fileName.Replace(replacement.Key, string.Empty);
                }
            }
            else
            {
                fileName = fileName.Replace(replacement.Key, replacement.Value);
            }
        }


        return fileName.RemoveIllegalCharacters().RemoveTrailingSymbols();
    }

    public static string RemoveIllegalCharacters(this string illegalString)
    {
        // Define a dictionary of illegal characters and their replacements
        var replacements = new Dictionary<string, string>
        {
            { @"\", " " },
            { "/", " " },
            { ":", "-" },
            { "*", " " },
            { "?", " " },
            { "\"", " " },
            { "<", " " },
            { ">", " " },
            { "|", " " },
            { "'", "" }
        };

        // Replace each illegal character in the string
        foreach (var replacement in replacements)
        {
            illegalString = illegalString.Replace(replacement.Key, replacement.Value);
        }

        return illegalString;
    }

    /// <summary>
    /// Builds a transmittal sheet number from a configured first number and the transmittal ID.
    /// </summary>
    /// <param name="firstNumber">Configured first number, e.g. 5000 or 00001.</param>
    /// <param name="transmittalId">The transmittal ID to offset from the configured first number.</param>
    /// <param name="fallbackWidth">Pad width used when firstNumber is blank or invalid.</param>
    /// <returns>Computed number string preserving configured width where applicable.</returns>
    public static string BuildTransmittalSheetNumber(this string firstNumber, int transmittalId, int fallbackWidth = 4)
    {
        if (string.IsNullOrWhiteSpace(firstNumber) ||
            !long.TryParse(firstNumber.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var baseNumber))
        {
            return transmittalId.ToString(CultureInfo.InvariantCulture).PadLeft(fallbackWidth, '0');
        }

        var output = (baseNumber + transmittalId).ToString(CultureInfo.InvariantCulture);
        var configuredWidth = firstNumber.Trim().Length;

        return output.Length >= configuredWidth
            ? output
            : output.PadLeft(configuredWidth, '0');
    }

    public static string RemoveTrailingSymbols(this string inputString)
    {
        if (string.IsNullOrEmpty(inputString))
        {
            return inputString;
        }

        // remove trailing spaces and non-alphanumeric characters
        inputString.Trim();
        while (inputString.Length > 0 && !Char.IsLetterOrDigit(inputString[inputString.Length - 1]))
        {
            inputString = inputString.Remove(inputString.Length - 1, 1);
        }
        return inputString;
    }

    public static string ToCompactName(this string value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        var result = new StringBuilder(value.Length);
        var capitalizeNextCharacter = true;

        foreach (var character in value)
        {
            if (!char.IsLetterOrDigit(character))
            {
                capitalizeNextCharacter = true;
                continue;
            }

            if (capitalizeNextCharacter && char.IsLetter(character))
            {
                result.Append(char.ToUpperInvariant(character));
            }
            else
            {
                result.Append(character);
            }

            capitalizeNextCharacter = false;
        }

        return result.ToString();
    }

    public static string ToDisplayName(this string value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        if (value.Length == 0)
        {
            return value;
        }

        var normalizedValue = new StringBuilder(value.Length * 2);

        for (var index = 0; index < value.Length; index++)
        {
            var currentCharacter = value[index];

            if (!char.IsLetterOrDigit(currentCharacter))
            {
                normalizedValue.Append(' ');
                continue;
            }

            if (index > 0 && RequiresWordBoundary(value, index))
            {
                normalizedValue.Append(' ');
            }

            normalizedValue.Append(currentCharacter);
        }

        var words = normalizedValue
            .ToString()
            .Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
        var titleCase = CultureInfo.InvariantCulture.TextInfo;

        return string.Join(
            " ",
            words.Select(word => KnownAcronyms.Contains(word)
                ? word
                : titleCase.ToTitleCase(word.ToLowerInvariant())));
    }

    public static string ToTitleCase(this string value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        if (value.Length == 0)
        {
            return value;
        }

        var textInfo = CultureInfo.CurrentCulture.TextInfo;
        return textInfo.ToTitleCase(value.ToLower(CultureInfo.CurrentCulture));
    }

    public static bool IsValidEmailAddress(this string inputString)
    {
        if (string.IsNullOrWhiteSpace(inputString))
        {
            return false;
        }

        try
        {
            // Normalize the domain
            inputString = Regex.Replace(inputString, @"(@)(.+)$", DomainMapper, RegexOptions.None, TimeSpan.FromMilliseconds(200));

            // Examines if the email is in proper form
            if (!Regex.IsMatch(inputString, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250)))
            {
                return false;
            }
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
        catch (ArgumentException)
        {
            return false;
        }

        return true;
    }

    private static string RemoveTrailingSeparator(string input, string tag) 
    {
        var separators = new[] { "-", "_", " ", @"\" };
        foreach (var separator in separators)
        {
            //input = Regex.Replace(input, $@"\{separator}{tag}\{separator}", string.Empty);
            //input = Regex.Replace(input, $@"\{separator}{tag}", string.Empty);
            //input = Regex.Replace(input, $@"{tag}\{separator}", string.Empty);
            input = Regex.Replace(input, $@"{Regex.Escape(tag)}{Regex.Escape(separator)}", string.Empty);
        }
        return input;
    }

    private static string DomainMapper(Match match)
    {
        // Use IdnMapping class to convert Unicode domain names.
        var idn = new IdnMapping();

        // Pull out and process domain name (throws ArgumentException on invalid)
        var domainName = idn.GetAscii(match.Groups[2].Value);

        return match.Groups[1].Value + domainName;
    }

    private static bool RequiresWordBoundary(string value, int index)
    {
        var previousCharacter = value[index - 1];
        var currentCharacter = value[index];

        if (!char.IsLetterOrDigit(previousCharacter))
        {
            return false;
        }

        if (char.IsDigit(currentCharacter) && char.IsLetter(previousCharacter))
        {
            return true;
        }

        if (!char.IsUpper(currentCharacter))
        {
            return false;
        }

        if (char.IsLower(previousCharacter) || char.IsDigit(previousCharacter))
        {
            return true;
        }

        return index + 1 < value.Length &&
               char.IsUpper(previousCharacter) &&
               char.IsLower(value[index + 1]);
    }

    private static readonly HashSet<string> KnownAcronyms = new(StringComparer.OrdinalIgnoreCase)
    {
        "BIM",
        "DWF",
        "DWG",
        "DXF",
        "HTML",
        "HVAC",
        "IFC",
        "MEP",
        "PDF"
    };
}
