using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;
using Nice3point.Revit.Toolkit;
using Nice3point.Revit.Toolkit.External;
using Serilog.Context;
using System.IO;
using Transmittal.Messages;
using Transmittal.Models;

namespace Transmittal.Commands;

[Transaction(TransactionMode.Manual)]
internal class CommandImportSettings : ExternalCommand
{
    private readonly ILogger<CommandImportSettings> _logger = Host.GetService<ILogger<CommandImportSettings>>();

    public override void Execute()
    {
        using (LogContext.PushProperty("UsageTracking", true))
        {
            _logger.LogInformation("{command}", nameof(CommandImportSettings));
        }

        App.CachedUiApp = RevitContext.UiApplication;
        App.RevitDocument = RevitContext.ActiveDocument;

        string jsonFilePath;

        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "Transmittal Settings File (*.json)|*.json",
            Title = "Select the Transmittal settings file",
            InitialDirectory = Path.GetDirectoryName(Environment.SpecialFolder.MyComputer.ToString())
        };

        if (dialog.ShowDialog() == true)
        {
            if (dialog.CheckFileExists)
            {
                jsonFilePath = dialog.FileName;

                if (!ImportSettingsJsonValidator.TryReadAndDeserializeSettings(jsonFilePath, out var settings, out var errorMessage))
                {
                    var errorDialog = new TaskDialog("Transmittal")
                    {
                        MainContent = errorMessage,
                        CommonButtons = TaskDialogCommonButtons.Close
                    };
                    errorDialog.Show();
                    return;
                }

                var newView = new Views.SettingsView();

                WeakReferenceMessenger.Default.Send(new ImportSettingsMessage(settings));

                newView.ShowDialog();
            }
        }
    }

}
