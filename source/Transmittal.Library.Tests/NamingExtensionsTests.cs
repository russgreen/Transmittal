using System;
using Transmittal.Library.Extensions;
using Transmittal.Library.Models;


namespace Transmittal.Library.Tests;
public class NamingExtensionsTests
{
    //[Theory]
    //[InlineData(@"C:\Users\PDF\2023\02\01", @"C:\Users\<Format>\<DateYYYY>\<DateMM>\<DateDD>", "PDF", 2023, 02, 01)]
    [Test]
    public async Task ParseFolderName_ShouldReplaceTagsInFolderPath() //string expected, string path, string format, int year, int month, int day)
    {
        // Arrange
        var path = @"C:\Users\<Format>\<SheetCollection>\<Package>\<DateYYYY>\<DateMM>\<DateDD>";
        var format = "PDF";
        var package = "package name";
        var sheetCollection = "sheet collection";

        // Act
        var result = path.ParseFolderName(format, package, sheetCollection);

        // Assert
        await Assert.That(result).Contains(format);

        await Assert.That(result).Contains(package);
        await Assert.That(result).Contains(sheetCollection);

        await Assert.That(result).Contains(DateTime.Now.Year.ToString());
        await Assert.That(result).Contains(DateTime.Now.ToString("MM"));
        await Assert.That(result).Contains(DateTime.Now.ToString("dd"));
    }


    [Test]
    [Arguments(@"C:\Users\PDF\package name", @"C:\Users\<Format>\<Package>", "PDF", "package name", "sheet collection")]
    [Arguments(@"C:\Users\package name\PDF", @"C:\Users\<Package>\<Format>", "PDF", "package name", "")]
    [Arguments(@"C:\Users\PDF\sheet collection", @"C:\Users\<Format>\<SheetCollection>", "PDF", "package name", "sheet collection")]
    [Arguments(@"C:\Users\CDE", @"C:\Users\<Package>\<Format>", "CDE", "", "")]
    [Arguments(@"C:\Users\PDF\<DateYYYY>\<DateYY><DateMM><DateDD>", @"C:\Users\<Format>\<DateYYYY>\<DateYY><DateMM><DateDD>", "PDF", "package name", "sheet collection")]
    public async Task ParseFolderName_ShouldReplaceTagsInFolderPath2(string expected, string path, string format, string package, string sheetCollection) //string expected, string path, string format, int year, int month, int day)
    {
        // Arrange
        expected = expected.Replace("<DateYYYY>", DateTime.Now.Year.ToString());
        expected = expected.Replace("<DateYY>", DateTime.Now.ToString("YY"));
        expected = expected.Replace("<DateMM>", DateTime.Now.ToString("MM"));
        expected = expected.Replace("<DateDD>", DateTime.Now.ToString("dd"));


        path = path.Replace("<DateYYYY>", DateTime.Now.Year.ToString());
        path = path.Replace("<DateYY>", DateTime.Now.ToString("YY"));
        path = path.Replace("<DateMM>", DateTime.Now.ToString("MM"));
        path = path.Replace("<DateDD>", DateTime.Now.ToString("dd"));

        // Act
        var result = path.ParseFolderName(format, package, sheetCollection);

        // Assert
        await Assert.That(result).IsEqualTo(expected); 
    }

    [Test]
    public async Task ParsePathWithEnvironmentVariables_ShouldReplaceEnvironmentVariableTagsInPath()
    {
        // Arrange
        var path = @"%UserProfile%\Documents\<Format>";
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Documents", "<Format>");

        // Act
        var result = path.ParsePathWithEnvironmentVariables();

        // Assert
        await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    [Arguments("12345_L1_Dr_A_A101_FloorPlan_P01", "<ProjNo>_<Level>_<Type>_<Role>_<SheetNo>_<SheetName>_<Rev>", "12345", "", "", "", "", "L1", "Dr", "A", "A101", "FloorPlan", "P01", "", "") ]
    [Arguments("0001-ORI-XX-XX-GA-A-0001 P01 FloorPlan", "<ProjNo>-ORI-<Volume>-<Level>-<Type>-<Role>-<SheetNo> <Rev> <SheetName>", "0001", "", "", "ORI", "XX", "XX", "GA", "A", "0001", "Floor Plan", "P01", "", "")]
    [Arguments("12345-L1-Dr-A-A101-FloorPlan-P01", "<ProjNo>-<Level>-<Type>-<Role>-<SheetNo>-<SheetName>-<Rev>", "12345", "", "", "", "", "L1", "Dr", "A", "A101", "FloorPlan", "P01", "", "")]
    [Arguments("0001-ORI-ZZ-XX-TL-A-0001-TransmittalRecord", "<ProjNo>-<Originator>-<Volume>-<Level>-<Type>-<Role>-<SheetNo>-<SheetName>-<Status>-<Rev>", "0001", "", "", "ORI", "ZZ", "XX", "TL", "A", "0001", "Transmittal Record", "", "", "")]
    [Arguments("0001-ORI-ZZ-XX-DR-A-0001-DrawingSheet-S3-P01", "<ProjNo>-<Originator>-<Volume>-<Level>-<Type>-<Role>-<SheetNo>-<SheetName>-<Status>-<Rev>", "0001", "", "", "ORI", "ZZ", "XX", "DR", "A", "0001", "Drawing Sheet", "P01", "S3", "")]
    [Arguments("0001-ORI-ZZ-XX-DR-A-0001-Drawing Sheet-S3-P01", "<ProjNo>-<Originator>-<Volume>-<Level>-<Type>-<Role>-<SheetNo>-<SheetName2>-<Status>-<Rev>", "0001", "", "", "ORI", "ZZ", "XX", "DR", "A", "0001", "Drawing Sheet", "P01", "S3", "")]
    [Arguments("0001-ORI-ZZ-XX-DR-A-0001 P01_Drawing Sheet", "<ProjNo>-<Originator>-<Volume>-<Level>-<Type>-<Role>-<SheetNo> <Rev>_<SheetName2>", "0001", "", "", "ORI", "ZZ", "XX", "DR", "A", "0001", "Drawing Sheet", "P01", "S3", "")]
    [Arguments("0001-ORI-ZZ-XX-TL-A-0001 TransmittalRecord", "<ProjNo>-<Originator>-<Volume>-<Level>-<Type>-<Role>-<SheetNo> <Rev>_<SheetName>", "0001", "", "", "ORI", "ZZ", "XX", "TL", "A", "0001", "Transmittal Record", "", "", "")]
    [Arguments("0001-ORI-ZZ-XX-DR-A-0001 Drawing Sheet", "<ProjNo>-<Originator>-<Volume>-<Level>-<Type>-<Role>-<SheetNo> <Rev>_<SheetName2>", "0001", "", "", "ORI", "ZZ", "XX", "DR", "A", "0001", "Drawing Sheet", "", "", "")]
    [Arguments("2594-ORI-26-K38-DR-A-2340-P03-S2_LevelK38WallTypesPlan", "<ProjId>-<Originator>-<Volume>-<Level>-<Type>-<Role>-<SheetNo>-<Rev>-<Status>_<SheetName>", "", "2594", "", "ORI", "26", "K38", "DR", "A", "2340", "Level K38 Wall Types Plan", "P03", "S2", "")]
    public async Task ParseFilename_ShouldReplaceTagsInFilename(string expected, string filenameFilter, string projNo, string projID, string projName, string originator, 
        string volume, string level, string type, string role, string sheetNo, string sheetName, string rev, string status, string statusDescription)
    {
        // Arrange

        // Act
        var result = filenameFilter.ParseFilename(projNo, projID, projName, originator, volume, level, type, role, sheetNo, sheetName, rev, status, statusDescription);

        // Assert
        await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public async Task ParseFilename_ShouldReplaceExtTagWithUppercaseExtension()
    {
        // Arrange
        var filenameFilter = "<ProjNo>-<Ext>";

        // Act
        var result = filenameFilter.ParseFilename("0001", "", "", "ORI", "ZZ", "XX", "DR", "A", "A101", "Drawing Sheet", "P01", "S3", "", ".pdf");

        // Assert
        await Assert.That(result).IsEqualTo("0001-PDF");
    }

    [Test]
    [Arguments("FloorPlan", "Floor Plan")]
    [Arguments("SiteAnalysisPlan", "SiteAnalysisPlan")]
    [Arguments("LevelK38WallTypesPlan", "Level K38 Wall Types Plan")]
    [Arguments("ForCoOrdination", "for co-ordination")]
    [Arguments("01GroundFloor", "01 - Ground Floor")]
    public async Task ToCompactName_ShouldPreserveFilenameIdentifierBehavior(string expected, string input)
    {
        var result = input.ToCompactName();

        await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public async Task ToCompactName_ShouldPreserveEmptyInput()
    {
        await Assert.That(string.Empty.ToCompactName()).IsEmpty();
    }

    [Test]
    public async Task ToCompactName_ShouldRejectNullInput()
    {
        await Assert.That(() => ((string)null!).ToCompactName()).Throws<ArgumentNullException>();
    }

    [Test]
    [Arguments("Floor Plan", "FloorPlan")]
    [Arguments("Site Analysis Plan", "SiteAnalysisPlan")]
    [Arguments("Level K 38 Wall Types Plan", "LevelK38WallTypesPlan")]
    [Arguments("HTML Plan 2", "HTMLPlan2")]
    [Arguments("01 Ground Floor", "01GroundFloor")]
    [Arguments("A 101 Floor Plan", "A101FloorPlan")]
    public async Task ToDisplayName_ShouldPreserveSheetNameBehavior(string expected, string input)
    {
        var result = input.ToDisplayName();

        await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public async Task ToDisplayName_ShouldPreserveEmptyInput()
    {
        await Assert.That(string.Empty.ToDisplayName()).IsEmpty();
    }

    [Test]
    public async Task ToDisplayName_ShouldRejectNullInput()
    {
        await Assert.That(() => ((string)null!).ToDisplayName()).Throws<ArgumentNullException>();
    }

    [Test]
    [Arguments("For Information", "FOR INFORMATION")]
    [Arguments("For Co-Ordination", "for co-ordination")]
    [Arguments("Preliminary Wip", "PRELIMINARY WIP")]
    [Arguments("Aim Authorization", "AIM AUTHORIZATION")]
    public async Task ToTitleCase_ShouldPreserveDocumentStatusBehavior(string expected, string input)
    {
        var result = input.ToTitleCase();

        await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public async Task ToTitleCase_ShouldPreserveEmptyInput()
    {
        await Assert.That(string.Empty.ToTitleCase()).IsEmpty();
    }

    [Test]
    public async Task ToTitleCase_ShouldRejectNullInput()
    {
        await Assert.That(() => ((string)null!).ToTitleCase()).Throws<ArgumentNullException>();
    }

    [Test]
    public async Task DocumentStatus_ShouldUseTitleCasedDescription()
    {
        var document = new DocumentModel
        {
            DrgStatus = "S3",
            DrgStatusDescription = "FOR REVIEW AND COMMENT"
        };

        await Assert.That(document.DocumentStatus).IsEqualTo("S3 - For Review And Comment");
    }

    [Test]
    public async Task RemoveIllegalCharacters_ShouldRemoveIllegalCharactersFromInputString()
    {
        // Arrange
        var illegalString = @"\/:*?<>|";

        // Act
        var result = illegalString.RemoveIllegalCharacters();

        // Assert
        await Assert.That(result).IsEqualTo("  -     ");
    }

    [Test]
    [Arguments("12345_L1_Dr_A_A101_FloorPlan", "12345_L1_Dr_A_A101_FloorPlan___")]
    [Arguments("12345_L1_Dr_A_A101_FloorPlan", "12345_L1_Dr_A_A101_FloorPlan--")]
    [Arguments("12345_L1_Dr_A_A101_FloorPlan", "12345_L1_Dr_A_A101_FloorPlan *")]
    [Arguments("12345_L1_Dr_A_A101_FloorPlan", "12345_L1_Dr_A_A101_FloorPlan >")]
    [Arguments("12345_L1_Dr_A_A101_FloorPlan", "12345_L1_Dr_A_A101_FloorPlan | ")]
    public async Task RemoveTrailingSymbols_ShouldRemoveTrailingSymbolsFromInputString(string expected, string input)
    {
        // Arrange

        // Act
        var result = input.RemoveTrailingSymbols();

        // Assert
        await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    [Arguments("5010", "5000", 10)]
    [Arguments("00011", "00001", 10)]
    [Arguments("0010", "", 10)]
    [Arguments("0010", "not-a-number", 10)]
    public async Task BuildTransmittalSheetNumber_ShouldUseConfiguredFirstNumberOffset(string expected, string firstNumber, int transmittalId)
    {
        var result = firstNumber.BuildTransmittalSheetNumber(transmittalId);
        await Assert.That(result).IsEqualTo(expected);
    }
}
