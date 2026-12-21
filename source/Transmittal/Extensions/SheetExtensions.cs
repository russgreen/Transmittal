using Autodesk.Revit.DB;
using Nice3point.Revit.Extensions;
using Nice3point.Revit.Extensions.Runtime;
using Transmittal.Models;

namespace Transmittal.Extensions;

#if !NET6_0_OR_GREATER
using ArgumentNullExceptionImpl = ArgumentNullExceptionCompat;
#else
using ArgumentNullExceptionImpl = System.ArgumentNullException;
#endif
internal static class SheetExtensions
{
    public static FamilyInstance GetTitleBlockFamilyInstance(this ViewSheet sheet)
    {
        return new FilteredElementCollector(sheet.Document, sheet.Id)
            .OfCategory(BuiltInCategory.OST_TitleBlocks)
            .OfClass(typeof(FamilyInstance))
            .Cast<FamilyInstance>()
            .FirstOrDefault(fi => fi.OwnerViewId == sheet.Id);
    }

    public static List<ViewSchedule> GetSchedulesOnSheet(this ViewSheet sheet)
    {
        var schedules = sheet.Document.CollectElements()
            .OfClass(typeof(ScheduleSheetInstance))
            .Cast<ScheduleSheetInstance>()
            .Where(vs => vs.OwnerViewId == sheet.Id)
            .Select(sheetSchedule => sheet.Document.GetElement(sheetSchedule.ScheduleId))
            .OfType<ViewSchedule>()
            .ToList();

        return schedules;
    }

    public static string GetPaperSize(this ViewSheet sheet)
    {
        ArgumentNullExceptionImpl.ThrowIfNull(sheet);
        return sheet.GetPaperSizeModel().Name;
    }

    public static ExportPaperFormat GetExportPaperFormat(this ViewSheet sheet)
    {
        var paper = sheet.GetPaperSizeModel();

        switch (paper.Name)
        {
            case "A0":
                {
                    return ExportPaperFormat.ISO_A0;
                }

            case "A1":
                {
                    return ExportPaperFormat.ISO_A1;
                }

            case "A2":
                {
                    return ExportPaperFormat.ISO_A2;
                }

            case "A3":
                {
                    return ExportPaperFormat.ISO_A3;
                }

            case "A4":
                {
                    return ExportPaperFormat.ISO_A4;
                }

            case "B0":
                {
                    return ExportPaperFormat.Default; // ISO_B0 does not exist in API
                }

            case "B1":
                {
                    return ExportPaperFormat.ISO_B1;
                }

            case "B2":
                {
                    return ExportPaperFormat.ISO_B2;
                }

            case "B3":
                {
                    return ExportPaperFormat.ISO_B3;
                }

            case "B4":
                {
                    return ExportPaperFormat.ISO_B4;
                }

            default:
                {
                    return ExportPaperFormat.Default;
                }
        }
    }

    public static PaperSizeModel GetPaperSizeModel(this ViewSheet sheet)
    {
        ArgumentNullExceptionImpl.ThrowIfNull(sheet);

        if (TryGetPaperDimensions(sheet, out var width, out var height))
        {
            return GetPaperSizeModel(width, height);
        }

        return sheet.GetTitleBlockFamilyInstance().GetPaperSizeModel();
    }

    public static PaperSizeModel GetPaperSizeModel(this FamilyInstance? titleBlock)
    {
        if (!TryGetPaperDimensions(titleBlock, out var width, out var height))
        {
            width = default;
            height = default;
        }

        return GetPaperSizeModel(width, height);
    }

    private static PaperSizeModel GetPaperSizeModel(double width, double height)
    {
        var paper = (from supportedPaperSize in SupportedPaperSizes()
                     where
                        (supportedPaperSize.Width == width & supportedPaperSize.Height == height) ||
                        (supportedPaperSize.Width == height & supportedPaperSize.Height == width)
                     select supportedPaperSize).FirstOrDefault();

        if (paper is not null)
        {
            return paper;
        }

        return new PaperSizeModel { Name = $"{width} x {height}", Width = width, Height = height };
    }

    private static bool TryGetPaperDimensions(Element? element, out double width, out double height)
    {
        width = default;
        height = default;

        if (element is null)
        {
            return false;
        }

        var widthParameter = element.get_Parameter(BuiltInParameter.SHEET_WIDTH);
        var heightParameter = element.get_Parameter(BuiltInParameter.SHEET_HEIGHT);

        if (widthParameter is null || heightParameter is null)
        {
            return false;
        }

        width = Math.Round(widthParameter.AsDouble().FootToMm(), 0);
        height = Math.Round(heightParameter.AsDouble().FootToMm(), 0);
        return true;
    }

    private static List<Models.PaperSizeModel> SupportedPaperSizes()
    {
        List<Models.PaperSizeModel> paperSizes = new();

        paperSizes.Clear();
        paperSizes.Add(new Models.PaperSizeModel() { Width = 1189d, Height = 841d, Name = "A0" });
        paperSizes.Add(new Models.PaperSizeModel() { Width = 1188d, Height = 840d, Name = "A0" });
        paperSizes.Add(new Models.PaperSizeModel() { Width = 1190d, Height = 840d, Name = "A0" });
        paperSizes.Add(new Models.PaperSizeModel() { Width = 841d, Height = 594d, Name = "A1" });
        paperSizes.Add(new Models.PaperSizeModel() { Width = 840d, Height = 594d, Name = "A1" });
        paperSizes.Add(new Models.PaperSizeModel() { Width = 594d, Height = 420d, Name = "A2" });
        paperSizes.Add(new Models.PaperSizeModel() { Width = 420d, Height = 297d, Name = "A3" });
        paperSizes.Add(new Models.PaperSizeModel() { Width = 297d, Height = 210d, Name = "A4" });
        paperSizes.Add(new Models.PaperSizeModel() { Width = 210d, Height = 297d, Name = "A4" });
        paperSizes.Add(new Models.PaperSizeModel() { Width = 1414d, Height = 1000d, Name = "ISO B0" });
        paperSizes.Add(new Models.PaperSizeModel() { Width = 1000d, Height = 707d, Name = "ISO B1" });
        paperSizes.Add(new Models.PaperSizeModel() { Width = 707d, Height = 500d, Name = "ISO B2" });
        paperSizes.Add(new Models.PaperSizeModel() { Width = 500d, Height = 353d, Name = "ISO B3" });
        paperSizes.Add(new Models.PaperSizeModel() { Width = 353d, Height = 250d, Name = "ISO B4" });

        return paperSizes;
    }
}
