using Autodesk.Revit.DB;

namespace Transmittal.Services;

internal interface IExportXLSXService
{
    /// <summary>
    /// Schedile export to Excel
    /// </summary>
    /// <param name="exportSchedule"></param>
    /// <param name="exportFileName"></param>
    /// <param name="exportDocument"></param>
    /// <returns>full path to the exported file</returns>
    string ExportScheduleToExcel(ViewSchedule exportSchedule, string exportFileName, Document exportDocument);
}
