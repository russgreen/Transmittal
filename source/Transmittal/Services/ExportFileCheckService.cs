using Transmittal.Enums;
using Transmittal.Extensions;
using Transmittal.Library.Extensions;
using Transmittal.Library.Services;
using Transmittal.Models;
using System.IO;
using Transmittal.Messages;
using CommunityToolkit.Mvvm.Messaging;

namespace Transmittal.Services;

internal class ExportFileCheckService : IExportFileCheckService
{
    private readonly ISettingsService _settingsService;

    public ExportFileCheckService(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    public Task<IReadOnlyList<ExportFileCheckResult>> CheckExportFilesAsync(
        IReadOnlyCollection<DrawingSheetModel> sheets,
        bool enablePerSheetExportFormats,
        bool exportPDF,
        bool exportDWG,
        bool exportDWF,
        bool exportXLSX,
        CancellationToken cancellationToken = default)
    {
        if (sheets.Count == 0)
        {
            return Task.FromResult<IReadOnlyList<ExportFileCheckResult>>(Array.Empty<ExportFileCheckResult>());
        }

        return Task.Run<IReadOnlyList<ExportFileCheckResult>>(() =>
        {
            WeakReferenceMessenger.Default.Send(new FileCheckMessage($"Checking for existing export files ..."));

            var results = new List<ExportFileCheckResult>();

            foreach (var sheet in sheets)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return results;
                }

                var exportPdf = enablePerSheetExportFormats ? sheet.ExportPDF == true : exportPDF;
                var exportDwg = enablePerSheetExportFormats ? sheet.ExportDWG == true : exportDWG;
                var exportDwf = enablePerSheetExportFormats ? sheet.ExportDWF == true : exportDWF;
                var exportXlsx = enablePerSheetExportFormats ? sheet.ExportXLSX == true : exportXLSX;

                if (!exportPdf && !exportDwg && !exportDwf && !exportXlsx)
                {
                    continue;
                }

                if (exportPdf)
                {
                    var pdfFileName = ParseSheetFileName(sheet, ".pdf");

                    results.Add(CreateResult(sheet, ExportFormatType.PDF, pdfFileName, ".pdf"));
                }

                if (exportDwg)
                {
                    var dwgFileName = ParseSheetFileName(sheet, ".dwg");

                    results.Add(CreateResult(sheet, ExportFormatType.DWG, dwgFileName, ".dwg"));
                }

                if (exportDwf)
                {
                    var dwfFileName = ParseSheetFileName(sheet, ".dwf");

                    results.Add(CreateResult(sheet, ExportFormatType.DWF, dwfFileName, ".dwf"));
                }

                // one file per schedule on the sheet
                if (exportXlsx && sheet.ScheduleNames.Count > 0)
                {
                    var sheetFileName = ParseSheetFileName(sheet, ".xlsx");

                    foreach (var scheduleName in sheet.ScheduleNames)
                    {
                        results.Add(CreateResult(sheet, ExportFormatType.XLSX, scheduleName.ToScheduleFileName(sheetFileName), ".xlsx"));
                    }
                }
            }

            WeakReferenceMessenger.Default.Send(new FileCheckMessage(string.Empty));

            return results;
        });
    }

    private string ParseSheetFileName(DrawingSheetModel sheet, string extension)
    {
        return _settingsService.GlobalSettings.FileNameFilter.ParseFilename(
            _settingsService.GlobalSettings.ProjectNumber,
            _settingsService.GlobalSettings.ProjectIdentifier,
            _settingsService.GlobalSettings.ProjectName,
            sheet.DrgOriginator,
            sheet.DrgVolume,
            sheet.DrgLevel,
            sheet.DrgType,
            sheet.DrgRole,
            sheet.DrgNumber,
            sheet.DrgName,
            sheet.DrgRev,
            sheet.DrgStatus,
            sheet.DrgStatusDescription,
            extension);
    }

    private ExportFileCheckResult CreateResult(DrawingSheetModel sheet, ExportFormatType exportFormatType, string fileName, string extension)
    {
        var folderPath = GetFolderPath(exportFormatType, sheet);
        var outputPath = Path.Combine(folderPath, $"{fileName}{extension}");

        var result = new ExportFileCheckResult
        {
            SheetId = sheet.ID,
            SheetNumber = sheet.DrgNumber ?? string.Empty,
            Project = sheet.DrgProj ?? string.Empty,
            Originator = sheet.DrgOriginator ?? string.Empty,
            Role = sheet.DrgRole ?? string.Empty,
            Type = sheet.DrgType ?? string.Empty,
            Volume = sheet.DrgVolume ?? string.Empty,
            Level = sheet.DrgLevel ?? string.Empty,
            Revision = sheet.DrgRev ?? string.Empty,
            ExportFormat = exportFormatType,
            OutputPath = outputPath,
            FileExists = File.Exists(outputPath)
        };

        return result;
    }

    private string GetFolderPath(ExportFormatType exportFormatType, DrawingSheetModel sheet)
    {
#if REVIT2025_OR_GREATER
        return _settingsService.GlobalSettings.DrawingIssueStore.ParseFolderName(exportFormatType.ToString(), sheet.DrgPackage, sheet.DrgSheetCollection);
#else
        return _settingsService.GlobalSettings.DrawingIssueStore.ParseFolderName(exportFormatType.ToString(), sheet.DrgPackage);
#endif
    }
}
